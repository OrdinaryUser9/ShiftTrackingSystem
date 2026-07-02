namespace HandoverTrackingSystem.Models;

public class Entity<TId>
{
    public TId Id { get; set; }
    public bool IsDeleted { get; set; }
    public DateOnly CreationDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly UpdateDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
}
