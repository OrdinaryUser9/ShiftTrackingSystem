using Core.Repositories;
using HandoverTrackingSystem.Models;

namespace Application.Repositories;

public interface IReportRepository : IAsyncRepository<Report, int>
{
    Task<Report> GetByIdWithVisitorsAsync(int id);
    // Task<Report> GetByIdWithVisitorsAndHandoverAsync(int id);
    Task<ICollection<Report>> GetAllWithHandoversAsync();
}