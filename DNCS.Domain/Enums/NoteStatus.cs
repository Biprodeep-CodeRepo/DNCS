namespace DNCS.Domain.Enums;

// FIX: order now follows the real lifecycle. Safe to renumber because the DB has no data yet.
// Draft -> Submitted -> Approved/Rejected -> Issued (an approved note gets issued/circulated)
public enum NoteStatus
{
    Draft = 1,
    Submitted = 2,
    Approved = 3,
    Rejected = 4,
    Issued = 5
}
