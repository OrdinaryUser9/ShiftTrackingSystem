using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IRolePermissionRepository : IAsyncRepository<RolePermission, int>
{
    //Task<ICollection<RolePermission>> GetAllAsync();

    //Task<RolePermission> GetByIdAsync(int id);

    //Task<RolePermission> AddAsync(RolePermission rolePermission);

    //Task<RolePermission> UpdateAsync(RolePermission rolePermission);

    //Task<RolePermission> DeleteAsync(int id);

    //Task<RolePermission> RemoveAsync(int id);
}
