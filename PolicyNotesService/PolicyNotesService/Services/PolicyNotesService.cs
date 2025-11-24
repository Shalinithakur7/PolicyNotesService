using PolicyNotesService.Models;
using PolicyNotesService.Repositories;

namespace PolicyNotesService.Services;

public class PolicyNotesService : IPolicyNotesService
{
    private readonly IPolicyNotesRepository _repository;
    public PolicyNotesService(IPolicyNotesRepository repository)
    {
        _repository = repository;
    }

    public Task<PolicyNote> AddNoteAsync(PolicyNote note) => _repository.AddNoteAsync(note);
    public Task<IEnumerable<PolicyNote>> GetNotesAsync() => _repository.GetNotesAsync();
    public Task<PolicyNote?> GetNoteByIdAsync(int id) => _repository.GetNoteByIdAsync(id);
}

