using DNCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNCS.Infrastructure.Persistence.Configurations;

public class NoteApprovalConfigurations : IEntityTypeConfiguration<NoteApproval>
{
    public void Configure(EntityTypeBuilder<NoteApproval> builder)
    {
        builder.ToTable("TBL_NOTE_APPROVALS");
        builder.HasKey(na => na.Id);

        builder.Property(na => na.Status).IsRequired();
        builder.Property(na => na.ApprovalType).IsRequired();

        builder.HasOne(na => na.Approver)
            .WithMany()
            .HasForeignKey("ApproverId")
            .OnDelete(DeleteBehavior.Restrict);

        // Approvals are read "for this note, in order" -- index that path.
        // NoteId is a shadow FK (no C# property); declare it so the index can reference it.
        builder.Property<Guid>("NoteId");
        builder.HasIndex("NoteId", nameof(NoteApproval.SequenceOrder));
    }
}
