using DNCS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DNCS.Infrastructure.Persistence.Configurations;

public class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("TBL_Employees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.FullName)
            .HasMaxLength(80)
            .IsRequired();
        builder.Property(e => e.EmployeeCode)
            .IsRequired()
            .HasMaxLength(20);

        // FIX: employee codes must be unique, otherwise GetByEmployeeCodeAsync picks one at random.
        builder.HasIndex(e => e.EmployeeCode).IsUnique();

        builder.HasOne(e => e.Designation);
        builder.HasOne(e => e.Department);

        builder.HasOne(e => e.Manager)
            .WithMany()
            .HasForeignKey("ManagerId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
