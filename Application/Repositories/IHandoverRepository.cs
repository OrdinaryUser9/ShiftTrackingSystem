using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IHandoverRepository : IAsyncRepository<Handover, int>
{
    //Task<ICollection<Handover>> GetAllAsync();

    //Task<Handover> GetByIdAsync(int id);

    //Task<Handover> AddAsync(Handover handover);

    //Task<Handover> UpdateAsync(Handover handover);

    //Task<Handover> DeleteAsync(int id);

    //Task<Handover> RemoveAsync(int id);
}
