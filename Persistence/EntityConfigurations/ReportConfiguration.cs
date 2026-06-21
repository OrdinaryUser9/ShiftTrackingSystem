using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfigurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports").HasKey(q => q.Id);
        builder.Property(q => q.Id).HasColumnName("Id");
        builder.HasIndex(q => q.Id);

        builder.Property(q => q.ReportDate).HasColumnName("ReportDate").IsRequired();
        builder.Property(q => q.CreatorId).HasColumnName("CreatorId").IsRequired();
        builder.Property(q => q.Note).HasColumnName("Note").IsRequired();
        builder.Property(q => q.Status).HasColumnName("Status").IsRequired();

        builder.HasOne(p => p.Shift).WithMany(rg => rg.Reports).HasForeignKey(p => p.ShiftId);
    }
}
