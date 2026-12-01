using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Application.Features.Notes.Create;

public class CreateNoteCommand
{
    public string Title { get; init; } = null!;
    public string Content { get; init; } = null!;
    public Guid CreatedByEmployeeID { get; init; }
}
