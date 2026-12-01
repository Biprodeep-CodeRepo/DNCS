using DNCS.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Features.Notes.Queries;

public class GetMyNotesQueryHandler(IUnitOfWork unitOfWork)
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<IReadOnlyList<NoteListItemDto>> HandleAsync(Guid employeeID)
    {
        var notes = await _unitOfWork.Notes.GetByCreatorsAsync(employeeID);

        return  notes.Select(n => new NoteListItemDto
        {
            Id = n.Id,
            Title = n.Title,
            Status = n.Status.ToString(),
            CreatedOn = n.CreatedAt
        }).ToList();
    }

}
