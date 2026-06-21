using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfigurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles").HasKey(k => k.Id);
        builder.Property(p => p.Id).HasColumnName("Id");
        builder.HasIndex(p => p.Id);

        builder.Property(u => u.Name).HasColumnName("Name").IsRequired().HasMaxLength(100);
        builder.Property(u => u.Description).HasColumnName("Description");
        Role[] RoleSeeds = {
            new Role
            {
                Id = 1,
                Name = "Admin",
            },
            new Role
            {
                Id = 2,
                Name = "Host",
            }
        };
        builder.HasData(RoleSeeds);
    }
}
