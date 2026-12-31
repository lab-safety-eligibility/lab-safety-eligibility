namespace Presentation.Models;

public record NotificationItem(
    string Key,
    string Kind,
    string Title,
    string Detail,
    bool IsRead);

public class NotificationsViewModel
{
    public IReadOnlyList<NotificationItem> Items { get; init; } = Array.Empty<NotificationItem>();
    public int UnreadCount => Items.Count(x => !x.IsRead);
}
