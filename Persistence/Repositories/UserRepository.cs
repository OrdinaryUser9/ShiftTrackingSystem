using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class UserRepository : EfBaseRepository<User, int, ShiftTrackingDbContext>, IUserRepository
{
    private readonly ShiftTrackingDbContext _context;

    public UserRepository(ShiftTrackingDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<bool> CheckUserInDb(string email, string password)
    {
        return await _context.Users.AnyAsync(u => u.Email  == email && u.Password == password);
    }

    public async Task<User> GetByEmailAsync(string email)
    {
        return await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
    }


}
