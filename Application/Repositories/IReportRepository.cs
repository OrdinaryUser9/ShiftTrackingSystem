using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IReportRepository : IAsyncRepository<Report, int>
{
    //Task<ICollection<Report>> GetAllAsync();

    //Task<Report> GetByIdAsync(int id);

    //Task<Report> AddAsync(Report report);

    //Task<Report> UpdateAsync(Report report);

    //Task<Report> DeleteAsync(int id);

    //Task<Report> RemoveAsync(int id);
}
