using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Features.Notes.Queries;

public class NoteListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedOn { get; init; }
}
