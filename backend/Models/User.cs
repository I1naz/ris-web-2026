namespace Backend.Models;

/// <summary>
/// Сущность государственного служащего / оператора МФЦ
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // Хранение хэша с солью (ASP.NET PasswordHasher)
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "Operator"; // Registrar | Operator | Manager
    public int? WindowNumber { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();
    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
}
