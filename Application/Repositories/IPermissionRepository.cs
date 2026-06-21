using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IPermissionRepository : IAsyncRepository<Permission, int>
{
    //Task<ICollection<Permission>> GetAllAsync();

    //Task<Permission> GetByIdAsync(int id);

    //Task<Permission> AddAsync(Permission permission);

    //Task<Permission> UpdateAsync(Permission permission);

    //Task<Permission> DeleteAsync(int id);

    //Task<Permission> RemoveAsync(int id);
}
