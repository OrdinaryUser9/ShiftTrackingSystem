using Application.Repositories;
using Core.Repositories;
using Domain.Entities;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class UserRoleRepository : EfBaseRepository<UserRole, int, ShiftTrackingDbContext>, IUserRoleRepository
{
    public UserRoleRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}