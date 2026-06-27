using Domain.Entities;

namespace HandoverTrackingSystem.Models;

public class User : Entity<int>
{
    public string FullName { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public string BadgeCode { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = [];
    public virtual ICollection<Handover> SenderHandovers { get; set; } = [];
    public virtual ICollection<Handover> AcceptorHandovers { get; set; } = [];

}

