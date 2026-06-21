using Domain.Enums;

namespace HandoverTrackingSystem.Models;

public class Handover : Entity<int>
{
    public int ReportId { get; set; }
    public Report Report { get; set; }

    public int AcceptorId { get; set; }
    public User Acceptor { get; set; }
    public string AcceptorNote { get; set; }

    public int SenderId { get; set; }
    public User Sender { get; set; }
    public string SenderNote { get; set; }


    public HandoverStatus Status { get; set; }
}
