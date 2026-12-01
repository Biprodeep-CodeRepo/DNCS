using DNCS.Domain.Commons;
using DNCS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Domain.Entities;

public class Note : BaseEntity
{
    private readonly List<NoteVersion> _versions = [];
    private readonly List<NoteApproval> _approvals = [];

    public string Title { get; private set; } = string.Empty;
    public NoteStatus Status { get; private set; }
    public Employee CreatedBy { get; private set; } = null!;

    public IReadOnlyCollection<NoteVersion> Versions => _versions.AsReadOnly();
    public IReadOnlyCollection<NoteApproval> Approvals => _approvals.AsReadOnly();

    protected Note() { }

    public Note(string title ,  string content , Employee createdBy)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("Title cannot be empty");
        Title = title.Trim();
        CreatedBy = createdBy ?? throw new ArgumentNullException(nameof(createdBy));
        Status = NoteStatus.Draft;

        AddVersion(content, createdBy);
    }

    public void Submit() 
    {
        if(Status != NoteStatus.Draft) throw new InvalidOperationException("Only draft notes can be submitted.");

        Status = NoteStatus.Submitted;
    }

    public void AddVersion(string content , Employee editedBy)
    {
        if(string.IsNullOrWhiteSpace(content)) throw new DomainException ("Content cannot be empty");

        _versions.Add(new NoteVersion(content, editedBy));
    }

    public void AddApproval(NoteApproval approval)
    {
        if (Status == NoteStatus.Approved || Status == NoteStatus.Rejected) throw new InvalidOperationException("Cannot add approval after note processed");

        _approvals.Add(approval);
    }
}
