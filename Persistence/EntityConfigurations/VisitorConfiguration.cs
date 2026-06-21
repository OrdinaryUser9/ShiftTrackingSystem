using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfigurations;

public class VisitorConfiguration : IEntityTypeConfiguration<Visitor>
{
    public void Configure(EntityTypeBuilder<Visitor> builder)
    {
        builder.ToTable("Visitors").HasKey(k => k.Id);
        builder.Property(p => p.Id).HasColumnName("Id");
        builder.HasIndex(p => p.Id);

        builder.Property(u => u.FullName).HasColumnName("FullName").IsRequired().HasMaxLength(100);
        builder.Property(u => u.DocumentName).HasColumnName("DocumentName").IsRequired().HasMaxLength(100);
        builder.Property(u => u.VisitorType).HasColumnName("VisitorType").IsRequired().HasMaxLength(100);
        builder.Property(u => u.EntryTime).HasColumnName("EntryTime").IsRequired();
        builder.Property(u => u.LeaveTime).HasColumnName("LeaveTime").IsRequired();

        builder.HasOne(p => p.Report).WithMany(rg => rg.Visitors).HasForeignKey(p => p.ReportId);
    }
}
