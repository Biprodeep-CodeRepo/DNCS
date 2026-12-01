using DNCS.Application.Interfaces.Repositories;
using DNCS.Domain.Entities;

namespace DNCS.Application.Features.Notes.Create;

public class CreateNoteHandler
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateNoteHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(CreateNoteCommand command)
    {
        var creator = await _unitOfWork.Employees.GetByIdAsync(command.CreatedByEmployeeID)
            ?? throw new ArgumentException("Invalid Employee ID");

        // The Note constructor already creates version 1.
        // FIX: removed the extra note.AddVersion(...) call that created a duplicate version.
        var note = new Note(
            title: command.Title,
            content: command.Content,
            createdBy: creator);

        await _unitOfWork.Notes.AddAsync(note);
        await _unitOfWork.SaveChangesAsync();

        return note.Id;
    }
}
