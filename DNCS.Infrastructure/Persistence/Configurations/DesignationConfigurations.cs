using DNCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DNCS.Infrastructure.Persistence.Configurations;

public class DesignationConfigurations : IEntityTypeConfiguration<Designation>
{
    public void Configure(EntityTypeBuilder<Designation> builder)
    {
        builder.ToTable("TBL_Designation");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.HeirarchyLevel)
            .IsRequired();

        builder.HasIndex(e => e.Title).IsUnique();
    }
}
