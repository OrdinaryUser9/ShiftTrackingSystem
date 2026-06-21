using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IRoleRepository : IAsyncRepository<Role, int>
{
    //Task<ICollection<Role>> GetAllAsync();

    //Task<Role> GetByIdAsync(int id);

    //Task<Role> AddAsync(Role role);

    //Task<Role> UpdateAsync(Role role);

    //Task<Role> DeleteAsync(int id);

    //Task<Role> RemoveAsync(int id);
}
