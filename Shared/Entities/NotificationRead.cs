namespace Shared.Entities;

public class NotificationRead
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public string Key { get; set; } = string.Empty;
    public DateTimeOffset ReadAt { get; set; } = DateTimeOffset.UtcNow;
}
