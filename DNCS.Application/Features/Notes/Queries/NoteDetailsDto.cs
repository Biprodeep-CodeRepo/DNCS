using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Features.Notes.Queries;

public class NoteDetailsDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime LastUpdatedOn { get; init; }
}
