using PolicyNotesService.Models;
using PolicyNotesService.Data;
using Microsoft.EntityFrameworkCore;

namespace PolicyNotesService.Repositories;

public class PolicyNotesRepository : IPolicyNotesRepository
{
    private readonly PolicyNotesDbContext _context;
    public PolicyNotesRepository(PolicyNotesDbContext context)
    {
        _context = context;
    }

    public async Task<PolicyNote> AddNoteAsync(PolicyNote note)
    {
        _context.PolicyNotes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    public async Task<IEnumerable<PolicyNote>> GetNotesAsync()
    {
        return await _context.PolicyNotes.ToListAsync();
    }

    public async Task<PolicyNote?> GetNoteByIdAsync(int id)
    {
        return await _context.PolicyNotes.FindAsync(id);
    }
}

