using Core.Repositories;
using HandoverTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Repositories;

public interface IReportRepository : IAsyncRepository<Report, int>
{
    public Task<Report> GetByIdWithVisitorsAsync(int id);
    public Task<Report> GetByIdWithVisitorsAndHandoverAsync(int id);
}
