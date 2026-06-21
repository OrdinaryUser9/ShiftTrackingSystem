namespace HandoverTrackingSystem.Models;

public class Permission : Entity<int>
{
    public string Type { get; set; }

    public ICollection<RolePermission> RolePermissions { get; set; } = [];
}
