using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories;

public interface IAsyncRepository<T, TEntityId> where T : Entity<TEntityId>
{
    Task<ICollection<T>> GetAllAsync();

    Task<T> GetByIdAsync(TEntityId id);

    Task<T> AddAsync(T entity);

    Task<T> UpdateAsync(T entity);

    Task<T> DeleteAsync(T entity);

    Task<T> RemoveAsync(T entity);
}
