using DNCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNCS.Infrastructure.Persistence.Configurations;

public class NoteConfigurations : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("TBL_NOTES");
        builder.HasKey(n => n.Id);

        // FIX: 25 chars was too short for an official note title.
        builder.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.Status)
            .IsRequired();

        builder.HasIndex(n => n.Status);

        builder.HasOne(n => n.CreatedBy)
            .WithMany()
            .HasForeignKey("CreatedById")
            .OnDelete(DeleteBehavior.Restrict);

        // FIX: IsRequired() makes NoteId NOT NULL -- a version can't exist without its note.
        builder.HasMany(n => n.Versions)
            .WithOne()
            .HasForeignKey("NoteId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // FIX: this FK was "ApproverId" -- the same column NoteApproval uses for the Employee.
        // One column can't point at both a Note and an Employee, so every approval insert failed.
        builder.HasMany(n => n.Approvals)
            .WithOne()
            .HasForeignKey("NoteId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        // EF needs to know to fill the private backing lists (_versions, _approvals).
        builder.Navigation(n => n.Versions).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(n => n.Approvals).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
