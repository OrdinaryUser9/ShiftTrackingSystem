using Domain.Enums;
using HandoverTrackingSystem.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;
using ShiftTrackingSystem.Models;

namespace HandoverTrackingSystem.BackgroundServices;

public class AutoSubmitReportsBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AutoSubmitReportsBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(5);

    public AutoSubmitReportsBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AutoSubmitReportsBackgroundService> logger)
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
                await AutoSubmitOutdatedReportsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while auto-submitting outdated reports.");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }

    private async Task AutoSubmitOutdatedReportsAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ShiftTrackingDbContext>(); // replace with your actual DbContext name

        var now = DateTime.Now;

        var draftReports = await dbContext.Set<Report>()
            .Include(r => r.Shift)
            .Where(r => !r.IsDeleted && r.Status == ReportStatus.IsDraft)
            .ToListAsync(ct);

        var outdated = draftReports.Where(r =>
        {
            var shiftEnd = ShiftTimeHelper.ComputeShiftEndDateTime(r.ReportDate, r.Shift.StartTime, r.Shift.EndTime);
            return shiftEnd.AddMinutes(30) < now;
        }).ToList();

        if (outdated.Count == 0)
        {
            _logger.LogInformation("No outdated reports found.");
            return;
        }

        foreach (var report in outdated)
        {
            report.Status = ReportStatus.AutoSubmitted;
            report.UpdateDate = DateOnly.FromDateTime(now);
        }

        await dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Auto-submitted {Count} outdated report(s).", outdated.Count);
    }
}