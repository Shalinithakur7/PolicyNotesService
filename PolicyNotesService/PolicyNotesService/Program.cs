using Microsoft.EntityFrameworkCore;
using PolicyNotesService.Models;
using PolicyNotesService.Data;
using PolicyNotesService.Repositories;
using PolicyNotesService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register EF Core InMemory DbContext
builder.Services.AddDbContext<PolicyNotesDbContext>(options =>
    options.UseInMemoryDatabase("PolicyNotesDb"));

// Register Repository and Service Layers
builder.Services.AddScoped<IPolicyNotesRepository, PolicyNotesRepository>();
builder.Services.AddScoped<IPolicyNotesService, PolicyNotesService.Services.PolicyNotesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Minimal API Endpoints

// Create a note
app.MapPost("/notes", async (PolicyNote note, IPolicyNotesService service) =>
{
    var added = await service.AddNoteAsync(note);
    return Results.Created($"/notes/{added.Id}", added);
});

// Get all notes
app.MapGet("/notes", async (IPolicyNotesService service) =>
{
    var notes = await service.GetNotesAsync();
    return Results.Ok(notes);
});

// Get note by Id
app.MapGet("/notes/{id:int}", async (int id, IPolicyNotesService service) =>
{
    var note = await service.GetNoteByIdAsync(id);
    return note is not null ? Results.Ok(note) : Results.NotFound();
});

// Optionally, add a root endpoint for health check
app.MapGet("/", () => "PolicyNotesService is running!");

app.Run();

// Needed for Integration Testing with WebApplicationFactory<Program>
public partial class Program { }

