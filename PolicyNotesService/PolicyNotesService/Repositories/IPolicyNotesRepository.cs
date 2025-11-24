using PolicyNotesService.Models;

namespace PolicyNotesService.Repositories;

public interface IPolicyNotesRepository
{
    Task<PolicyNote> AddNoteAsync(PolicyNote note);
    Task<IEnumerable<PolicyNote>> GetNotesAsync();
    Task<PolicyNote?> GetNoteByIdAsync(int id);
}

