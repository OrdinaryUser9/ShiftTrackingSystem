using Core.Repositories;
using HandoverTrackingSystem.Models;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IShiftRepository : IAsyncRepository<Shift, int>
{
    //Task<ICollection<Shift>> GetAllAsync();

    //Task<Shift> GetByIdAsync(int id);

    //Task<Shift> AddAsync(Shift shift);

    //Task<Shift> UpdateAsync(Shift shift);

    //Task<Shift> DeleteAsync(int id);

    //Task<Shift> RemoveAsync(int id);
}
