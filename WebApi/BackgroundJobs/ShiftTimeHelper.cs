namespace HandoverTrackingSystem.BackgroundServices;

public static class ShiftTimeHelper
{
    public static DateTime ComputeShiftEndDateTime(DateTime reportDate, TimeSpan shiftStart, TimeSpan shiftEnd)
    {
        var reportDay = reportDate.Date;

        // Overnight shift (e.g. Night Shift 20:00 -> 08:00): ends the NEXT calendar day
        if (shiftEnd < shiftStart)
            return reportDay.AddDays(1).Add(shiftEnd);

        return reportDay.Add(shiftEnd);
    }
}