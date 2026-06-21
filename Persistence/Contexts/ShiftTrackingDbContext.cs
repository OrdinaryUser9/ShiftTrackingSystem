using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Contexts;

public class ShiftTrackingDbContext : DbContext
{
    protected readonly IConfiguration _configuration;

    public DbSet<User> Users{ get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<Handover> Handovers { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<Shift> Shifts { get; set; }
    public DbSet<Visitor> Visitors { get; set; }

    //public ShiftTrackingDbContext(DbContextOptions<ShiftTrackingDbContext> options) : base(options)
    //{
    //}

    public ShiftTrackingDbContext(DbContextOptions<ShiftTrackingDbContext> options, IConfiguration configuration) : base(options)
    {
        _configuration = configuration;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShiftTrackingDbContext).Assembly);
    }



}
