using HandoverTrackingSystem.Models;

namespace ShiftTrackingSystem.Models;

public class Shift : Entity<int>
{
    public string Name { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    public virtual ICollection<Report> Reports { get; set; } = [];
}
