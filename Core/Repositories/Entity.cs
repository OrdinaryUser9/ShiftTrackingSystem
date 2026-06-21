namespace HandoverTrackingSystem.Models;

public class Entity<TId>
{
    public TId Id { get; set; }
    public bool IsDeleted { get; set; }
    public DateOnly CreationDate { get; set; }
    public DateOnly UpdateDate { get; set; }
}
