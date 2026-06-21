using Application.Repositories;
using Core.Repositories;
using Domain.Enums;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class HandoverRepository : EfBaseRepository<Handover, int, ShiftTrackingDbContext>, IHandoverRepository
{
    public HandoverRepository(ShiftTrackingDbContext context) : base(context)
    {
    }

    //private readonly ShiftTrackingDbContext _context;

    //public HandoverRepository(ShiftTrackingDbContext context)
    //{
    //    _context = context;
    //}

    //public async Task<ICollection<Handover>> GetAllAsync()
    //{
    //    var handover = await _context.Handovers.ToListAsync();

    //    return handover;
    //}

    //public async Task<Handover> GetByIdAsync(int id)
    //{
    //    var handover = await _context.Handovers.SingleOrDefaultAsync(q => q.Id == id);

    //    if (handover == null)
    //    {
    //        throw new Exception($"Handover with id {id} not found");
    //    }

    //    return handover;
    //}

    //public async Task<Handover> AddAsync(Handover handover)
    //{
    //    var addedHandovers = await _context.Handovers.ToListAsync();
    //    addedHandovers.Add(handover);

    //    await _context.SaveChangesAsync();

    //    return handover;
    //}

    //public async Task<Handover> DeleteAsync(int id)
    //{
    //    var handovers = await _context.Handovers.ToListAsync();

    //    var deletedHandover = handovers.SingleOrDefault(q => q.Id == id);

    //    deletedHandover.IsDeleted = true;

    //    await _context.SaveChangesAsync();

    //    return deletedHandover;
    //}


    //public async Task<Handover> RemoveAsync(int id)
    //{
    //    var handovers = await _context.Handovers.ToListAsync();

    //    var removedHandover = handovers.SingleOrDefault(q => q.Id == id);

    //    if(removedHandover == null)
    //    {
    //        throw new Exception("Handover not found");
    //    }

    //    handovers.Remove(removedHandover);

    //    await _context.SaveChangesAsync();

    //    return removedHandover;
    //}

    //public async Task<Handover> UpdateAsync(Handover handover)
    //{
    //    var updatedEntity = _context.Handovers.SingleOrDefaultAsync(q => q.Id == id);

    //    if(handover == null)
    //    {
    //        throw new Exception("Handover not found");
    //    }

    //    updatedEntity = handover;

    //    await _context.SaveChangesAsync();

    //    return updatedEntity;
    //}
}
