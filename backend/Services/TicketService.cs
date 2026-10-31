namespace Backend.Services;

/// <summary>
/// Сервис талонов (зарегистрирован через Dependency Injection)
/// </summary>
public class TicketService : ITicketService
{
    public string GetServiceStatus() => "TicketService is operational (memory storage in-progress)";
}
