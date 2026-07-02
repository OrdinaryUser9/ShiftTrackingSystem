using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace Persistence.Repositories;

public class ReportRepository : EfBaseRepository<Report, int, ShiftTrackingDbContext>, IReportRepository
{
    private readonly ShiftTrackingDbContext _context;

    public ReportRepository(ShiftTrackingDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Report> GetByIdWithVisitorsAsync(int id)
    {
        return await _context.Reports
            .Include(r => r.Visitors.Where(v => !v.IsDeleted))
            .SingleOrDefaultAsync(r => r.Id == id && !r.IsDeleted);
    }

    //public async Task<Report> GetByIdWithVisitorsAndHandoverAsync(int id)
    //{
    //    return await _context.Reports
    //        .Include(r => r.Visitors.Where(v => !v.IsDeleted))
    //        .Include(r => r.Handover)
    //        .SingleOrDefaultAsync(r => r.Id == id && !r.IsDeleted);
    //}

    public async Task<ICollection<Report>> GetAllWithHandoversAsync()
    {
        return await _context.Reports
            .Include(r => r.Handover)
            .Include(r => r.Visitors.Where(v => !v.IsDeleted))
            .Where(r => !r.IsDeleted)
            .ToListAsync();
    }
}