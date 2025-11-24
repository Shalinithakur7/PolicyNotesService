using Xunit;
using Moq;
using PolicyNotesService.Repositories;
using PolicyNotesService.Services;
using PolicyNotesService.Models;

public class PolicyNotesServiceTests
{
    [Fact]
    public async Task AddNoteAsync_ShouldAddNote()
    {
        var mockRepo = new Mock<IPolicyNotesRepository>();
        mockRepo.Setup(r => r.AddNoteAsync(It.IsAny<PolicyNote>()))
            .ReturnsAsync((PolicyNote n) => n);

        var service = new PolicyNotesService.Services.PolicyNotesService(mockRepo.Object);
        var note = new PolicyNote { PolicyNumber = "PN123", Note = "First Note" };

        var result = await service.AddNoteAsync(note);

        Assert.Equal("PN123", result.PolicyNumber);
        mockRepo.Verify(r => r.AddNoteAsync(note), Times.Once);
    }

    [Fact]
    public async Task GetNotesAsync_ShouldReturnNotes()
    {
        var notes = new List<PolicyNote> { new PolicyNote { PolicyNumber = "P1", Note = "Test" } };
        var mockRepo = new Mock<IPolicyNotesRepository>();
        mockRepo.Setup(r => r.GetNotesAsync()).ReturnsAsync(notes);

        var service = new PolicyNotesService.Services.PolicyNotesService(mockRepo.Object);

        var result = await service.GetNotesAsync();

        Assert.Single(result);
    }
}

