namespace Backend.Models;

/// <summary>
/// Сущность талона электронной очереди МФЦ
/// </summary>
public class Ticket
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "New"; // New | InProgress | Closed | Cancelled
    public int CreatedByUserId { get; set; } = 1;
    public int? AssigneeUserId { get; set; } // Идентификатор назначенного окна/оператора
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Навигационные свойства
    public Service? Service { get; set; }
    public User? CreatedByUser { get; set; }
    public User? AssigneeUser { get; set; }
}
