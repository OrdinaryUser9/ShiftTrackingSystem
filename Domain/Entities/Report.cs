using Domain.Enums;
using ShiftTrackingSystem.Models;

namespace HandoverTrackingSystem.Models;

public class Report : Entity<int>
{
    public DateTime ReportDate { get; set; }

    public int CreatorId { get; set; }
    public virtual User Creator { get; set; }

    public string Note { get; set; }

    public ReportStatus Status { get; set; }


    public int ShiftId { get; set; }
    public virtual Shift Shift { get; set; }

    public virtual ICollection<Handover> Handovers { get; set; } = [];
    public virtual ICollection<Visitor> Visitors { get; set; } = [];
}
