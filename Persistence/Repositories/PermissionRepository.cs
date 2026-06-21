using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class PermissionRepository : EfBaseRepository<Permission, int, ShiftTrackingDbContext>, IPermissionRepository
{
    public PermissionRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
