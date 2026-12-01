using DNCS.Application.Interfaces.Repositories;

namespace DNCS.Application.Features.Notes.Queries;

public class GetNoteDetailsQueryHandler(IUnitOfWork unitOfWork)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    /// <summary>
    /// Returns null when the note doesn't exist OR the requester isn't allowed to see it.
    /// We deliberately don't tell the caller which, so nobody can probe for valid note IDs.
    /// </summary>
    public async Task<NoteDetailsDto?> HandleAsync(Guid noteId, Guid requesterEmployeeId)
    {
        var note = await _unitOfWork.Notes.GetWithDetailsAsync(noteId);
        if (note is null) return null;

        // FIX (IDOR): before, any logged-in user could open any note by guessing its ID.
        // For now only the creator can view. When approvals are built, allow approvers here too.
        if (note.CreatedBy.Id != requesterEmployeeId) return null;

        var latestVersion = note.Versions.OrderByDescending(v => v.CreatedAt).FirstOrDefault();

        return new NoteDetailsDto
        {
            Id = note.Id,
            Title = note.Title,
            Status = note.Status.ToString(),
            Content = latestVersion?.Content ?? string.Empty,
            LastUpdatedOn = latestVersion?.CreatedAt ?? note.CreatedAt,
        };
    }
}
