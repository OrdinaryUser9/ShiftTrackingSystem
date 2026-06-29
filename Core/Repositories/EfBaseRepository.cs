using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Repositories;

public class EfBaseRepository<TEntity, TEntityId, TContext> : IAsyncRepository<TEntity, TEntityId>
    where TEntity : Entity<TEntityId>
    where TContext : DbContext
{
    protected readonly TContext _context;

    public EfBaseRepository(TContext context)
    {
        _context = context;
    }

    public IQueryable<TEntity> Query()
    {
        return _context.Set<TEntity>();
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        await _context.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        _context.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TEntity> DeleteAsync(TEntity entity)
    {
        if(entity != null)
        {
            entity.IsDeleted = true;
            _context.Update(entity);
            await _context.SaveChangesAsync();
        }

        return entity;
    }

    public async Task<TEntity> RemoveAsync(TEntity entity)
    {
        if(entity != null)
        {
            _context.Remove(entity);
            await _context.SaveChangesAsync();
        }

        return entity;
    }

    public async Task<ICollection<TEntity>> GetAllAsync()
    {
        return await Query().Where(e => !e.IsDeleted).ToListAsync();
    }

    public async Task<TEntity> GetByIdAsync(TEntityId id)
    {
        return await Query().SingleOrDefaultAsync(r => r.Id.Equals(id) && !r.IsDeleted);
    }
}
