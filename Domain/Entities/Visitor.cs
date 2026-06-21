using Domain.Enums;
using HandoverTrackingSystem.Models;

namespace ShiftTrackingSystem.Models;

public class Visitor : Entity<int>
{
    public string FullName { get; set; }

    public string DocumentName { get; set; }

    //public int? EmployeeId { get; set; }
    //public User? Employee { get; set; }

    public VisitorType VisitorType { get; set; }

    public DateTime EntryTime { get; set; }
    public DateTime LeaveTime { get; set; }

    public int ReportId { get; set; }
    public virtual Report Report { get; set; }
}
