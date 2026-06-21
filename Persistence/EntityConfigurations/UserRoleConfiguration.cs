using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.EntityConfigurations;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles").HasKey(k => k.Id);
        builder.Property(p => p.Id).HasColumnName("Id");
        builder.HasIndex(u => new { u.UserId, u.RoleId }, "UK_UserRoles_UserId_RoleId").IsUnique();

        builder.HasOne(u => u.User).WithMany(rg => rg.UserRoles).HasForeignKey(u => u.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(u => u.Role).WithMany(rg => rg.UserRoles).HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Cascade);
    }
}
