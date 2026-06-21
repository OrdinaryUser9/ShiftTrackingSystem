using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class RoleRepository : EfBaseRepository<Role, int, ShiftTrackingDbContext>, IRoleRepository
{
    public RoleRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
