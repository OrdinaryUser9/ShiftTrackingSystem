using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users").HasKey(k => k.Id);
        builder.Property(p => p.Id).HasColumnName("Id");
        builder.HasIndex(p => p.Id);

        builder.Property(u => u.FullName).HasColumnName("FullName").IsRequired().HasMaxLength(100);
        builder.Property(u => u.Username).HasColumnName("Username").IsRequired().HasMaxLength(100);
        builder.Property(u => u.Password).HasColumnName("Password").IsRequired().HasMaxLength(20);
        builder.Property(u => u.Email).HasColumnName("Email").IsRequired().HasMaxLength(100);
        builder.HasIndex(u => u.Email, "UK_Users_Email").IsUnique();

    }
}
