using Core.Repositories;
using Domain.Entities;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IUserRoleRepository : IAsyncRepository<UserRole, int>
{
    //Task<ICollection<UserRole>> GetAllAsync();

    //Task<UserRole> GetByIdAsync(int id);

    //Task<UserRole> AddAsync(UserRole visitor);

    //Task<UserRole> UpdateAsync(UserRole visitor);

    //Task<UserRole> DeleteAsync(int id);

    //Task<UserRole> RemoveAsync(int id);
}
