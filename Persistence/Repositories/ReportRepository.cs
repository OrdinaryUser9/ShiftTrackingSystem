using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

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

    public async Task<Report> GetByIdWithVisitorsAndHandoverAsync(int id)
    {
        return await _context.Reports
            .Include(r => r.Visitors.Where(v => !v.IsDeleted))
            .Include(r => r.Handovers)
            .SingleOrDefaultAsync(r => r.Id == id && !r.IsDeleted);
    }
}
