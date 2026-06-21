using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Persistence.Contexts;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class ShiftRepository : EfBaseRepository<Shift, int, ShiftTrackingDbContext>, IShiftRepository
{
    public ShiftRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
