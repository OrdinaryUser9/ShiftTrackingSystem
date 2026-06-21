using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class ReportRepository : EfBaseRepository<Report, int, ShiftTrackingDbContext>, IReportRepository
{
    public ReportRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
