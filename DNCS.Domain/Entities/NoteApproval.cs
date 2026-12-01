using DNCS.Domain.Commons;
using DNCS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Domain.Entities;

public class NoteApproval : BaseEntity
{
    public Employee Approver { get; private set; } = null!;
    public ApprovalStatus Status { get; private set; }
    public ApprovalType ApprovalType { get; private set; }
    public int SequenceOrder { get; private set; }

    protected NoteApproval() { }

    public NoteApproval(Employee approver , ApprovalType approvalType,int sequenceOrder)
    {
        Approver = approver ?? throw new ArgumentNullException(nameof(approver));
        Status = ApprovalStatus.Pending;
        ApprovalType = approvalType;
        SequenceOrder = sequenceOrder;
    }

    public void Approve()
    {
        if(Status != ApprovalStatus.Pending) throw new InvalidOperationException("Approval already proccessed.");

        Status = ApprovalStatus.Approved;
    }

    public void Reject()
    {
        if (Status != ApprovalStatus.Pending) throw new InvalidOperationException("Approval already proccessed.");

        Status = ApprovalStatus.Rejected;
    }
}
