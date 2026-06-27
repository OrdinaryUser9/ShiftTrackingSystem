using HandoverTrackingSystem.Models;

namespace ShiftTrackingSystem.Models;

public class Shift : Entity<int>
{
    public string Name { get; set; }

    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public virtual ICollection<Report> Reports { get; set; } = [];
}
