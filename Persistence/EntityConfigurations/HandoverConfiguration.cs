using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfigurations;

public class HandoverConfiguration : IEntityTypeConfiguration<Handover>
{
    public void Configure(EntityTypeBuilder<Handover> builder)
    {
        builder.ToTable("Handovers").HasKey(k => k.Id);
        builder.Property(p => p.Id).HasColumnName("Id");
        builder.HasIndex(p => p.Id);

        builder.Property(p => p.Status).HasColumnName("Status").IsRequired();

        builder.HasOne(p => p.Report).WithMany(rg => rg.Handovers).HasForeignKey(p => p.ReportId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(p => p.Acceptor).WithMany(rg => rg.AcceptorHandovers).HasForeignKey(p => p.AcceptorId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(p => p.Sender).WithMany(rg => rg.SenderHandovers).HasForeignKey(p => p.SenderId).OnDelete(DeleteBehavior.NoAction);
    }
}
