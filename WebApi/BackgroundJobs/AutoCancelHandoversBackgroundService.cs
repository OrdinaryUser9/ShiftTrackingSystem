using Domain.Enums;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

namespace HandoverTrackingSystem.BackgroundServices;

public class AutoCancelHandoversBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AutoCancelHandoversBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public AutoCancelHandoversBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AutoCancelHandoversBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await AutoCancelOutdatedHandoversAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while auto-cancelling outdated handovers.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task AutoCancelOutdatedHandoversAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ShiftTrackingDbContext>(); // replace with your actual DbContext name

        var now = DateTime.Now;

        var pendingHandovers = await dbContext.Set<Handover>()
            .Include(h => h.Report)
                .ThenInclude(r => r.Shift)
            .Where(h => !h.IsDeleted && h.Status == HandoverStatus.Pending)
            .ToListAsync(ct);

        var outdated = pendingHandovers.Where(h =>
        {
            var shiftEnd = ShiftTimeHelper.ComputeShiftEndDateTime(
                h.Report.ReportDate, h.Report.Shift.StartTime, h.Report.Shift.EndTime);
            return shiftEnd.AddMinutes(30) < now;
        }).ToList();

        if (outdated.Count == 0)
        {
            _logger.LogInformation("No outdated handovers found.");
            return;
        }

        foreach (var handover in outdated)
        {
            handover.Status = HandoverStatus.AutoCancelled;
            handover.UpdateDate = DateOnly.FromDateTime(now);
            // Report status intentionally left untouched
        }

        await dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Auto-cancelled {Count} outdated handover(s).", outdated.Count);
    }
}