using DNCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNCS.Infrastructure.Persistence.Configurations;

public class NoteVersionConfigurations : IEntityTypeConfiguration<NoteVersion>
{
    public void Configure(EntityTypeBuilder<NoteVersion> builder)
    {
        builder.ToTable("TBL_NOTE_VERSIONS");
        builder.HasKey(e => e.Id);
        builder.Property(nv => nv.Content)
            .IsRequired();
        builder.HasOne(nv => nv.EditedBy)
            .WithMany()
            .HasForeignKey("EditedById")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
