using Application.Repositories;
using Core.Repositories;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using ShiftTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Repositories;

public class VisitorRepository : EfBaseRepository<Visitor, int, ShiftTrackingDbContext>, IVisitorRepository
{
    public VisitorRepository(ShiftTrackingDbContext context) : base(context)
    {
    }
}
