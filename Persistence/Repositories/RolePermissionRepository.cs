using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class RolePermissionRepository : EfBaseRepository<RolePermission, int, ShiftTrackingDbContext>, IRolePermissionRepository
{
    public RolePermissionRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
