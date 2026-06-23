using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IUserRepository : IAsyncRepository<User, int>
{
    Task<User> GetByEmailAsync(string email);

    Task<bool> CheckUserInDb(string email, string password);

    //Task<ICollection<User>> GetAllAsync();

    //Task<User> GetByIdAsync(int id);

    //Task<User> AddAsync(User user);

    //Task<User> UpdateAsync(User user); 

    //Task<User> DeleteAsync(int id);

    //Task<User> RemoveAsync(int id);
}
