namespace Backend.Models;

/// <summary>
/// Сущность государственной услуги МФЦ (справочник)
/// </summary>
public class Service
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int StandardDurationMinutes { get; set; } = 15;
    public bool IsActive { get; set; } = true;

    // Навигационное свойство
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
