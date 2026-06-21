using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class UserRepository : EfBaseRepository<User, int, ShiftTrackingDbContext>, IUserRepository
{
    public UserRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
