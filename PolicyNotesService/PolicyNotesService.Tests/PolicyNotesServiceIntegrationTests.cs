using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PolicyNotesService.Models;
using Xunit;

public class PolicyNotesServiceIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public PolicyNotesServiceIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task PostNotes_ReturnsCreated()
    {
        var client = _factory.CreateClient();
        var note = new PolicyNote { PolicyNumber = "P567", Note = "Integration Test" };
        var response = await client.PostAsJsonAsync("/notes", note);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetNotes_ReturnsOk()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/notes");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetNoteById_ReturnsOkOrNotFound()
    {
        var client = _factory.CreateClient();
        var note = new PolicyNote { PolicyNumber = "P222", Note = "Integration Find Test" };
        var postResponse = await client.PostAsJsonAsync("/notes", note);
        var createdNote = await postResponse.Content.ReadFromJsonAsync<PolicyNote>();

        var getResponse = await client.GetAsync($"/notes/{createdNote!.Id}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var notFound = await client.GetAsync("/notes/9999");
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
    }
}

