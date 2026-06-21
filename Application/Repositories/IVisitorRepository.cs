using Core.Repositories;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IVisitorRepository : IAsyncRepository<Visitor, int>
{
    //Task<ICollection<Visitor>> GetAllAsync();

    //Task<Visitor> GetByIdAsync(int id);

    //Task<Visitor> AddAsync(Visitor visitor);

    //Task<Visitor> UpdateAsync(Visitor visitor);

    //Task<Visitor> DeleteAsync(int id);

    //Task<Visitor> RemoveAsync(int id);
}
