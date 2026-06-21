using Domain.Entities;

namespace HandoverTrackingSystem.Models;

public class Role : Entity<int>
{
    public string Name { get; set; }
    public string? Description { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = [];
    public virtual ICollection<RolePermission> Permissions { get; set; } = [];
}
