using System.Collections.Concurrent;
using Backend.Dtos;
using Backend.Models;

namespace Backend.Services;

public class TicketService : ITicketService
{
    // Потокобезопасная коллекция в оперативной памяти (ЛР8)
    private static readonly ConcurrentDictionary<int, Ticket> _tickets = new();
    private static int _nextId = 1;
    private static readonly object _idLock = new();

    static TicketService()
    {
        // Инициализация исходных учебных записей
        SeedInitialData();
    }

    private static void SeedInitialData()
    {
        AddSeed(new Ticket
        {
            Id = 1,
            Number = "A-101",
            Title = "Галимов Р. М. / Замена паспорта РФ",
            SiteId = 3,
            Description = "Достижение возраста 45 лет, комплект документов проверен.",
            Status = "New",
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow.AddMinutes(-30)
        });

        AddSeed(new Ticket
        {
            Id = 2,
            Number = "B-204",
            Title = "Николаева Е. С. / Регистрация прав ЕГРН",
            SiteId = 1,
            Description = "Договор купли-продажи квартиры, пакет на 3 объекта.",
            Status = "InProgress",
            AssigneeUserId = 4,
            CreatedAt = DateTime.UtcNow.AddMinutes(-20)
        });

        AddSeed(new Ticket
        {
            Id = 3,
            Number = "C-012",
            Title = "Васильев А. В. / Справка о несудимости",
            SiteId = 5,
            Description = "Готовый документ выдан заявителю лично под роспись.",
            Status = "Closed",
            AssigneeUserId = 2,
            CreatedAt = DateTime.UtcNow.AddMinutes(-10)
        });

        _nextId = 4;
    }

    private static void AddSeed(Ticket ticket)
    {
        _tickets[ticket.Id] = ticket;
    }

    public string GetServiceStatus() => "TicketService is operational (in-memory concurrent store)";

    public IEnumerable<TicketResponse> GetAll()
    {
        return _tickets.Values
            .OrderByDescending(t => t.Id)
            .Select(MapToResponse);
    }

    public TicketResponse? GetById(int id)
    {
        if (_tickets.TryGetValue(id, out var ticket))
        {
            return MapToResponse(ticket);
        }
        return null;
    }

    public TicketResponse Create(CreateTicketRequest request)
    {
        int id;
        lock (_idLock)
        {
            id = _nextId++;
        }

        var ticket = new Ticket
        {
            Id = id,
            Number = $"TKT-2026-{id:D4}",
            Title = request.Title.Trim(),
            SiteId = request.SiteId,
            Description = request.Description.Trim(),
            Status = "New", // Сервер строго устанавливает статус New
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _tickets[id] = ticket;
        return MapToResponse(ticket);
    }

    public (bool Found, bool Conflict, string? ErrorMessage, TicketResponse? Result) Assign(int id, AssignTicketRequest request)
    {
        if (!_tickets.TryGetValue(id, out var ticket))
        {
            return (false, false, null, null);
        }

        // Проверка бизнес-правила: нельзя назначать отмененный или закрытый талон
        if (ticket.Status is "Closed" or "Cancelled")
        {
            return (true, true, $"Нельзя назначить оператора: талон находится в финальном статусе '{ticket.Status}'.", null);
        }

        ticket.AssigneeUserId = request.AssigneeUserId;
        ticket.UpdatedAt = DateTime.UtcNow;

        return (true, false, null, MapToResponse(ticket));
    }

    public (bool Found, bool Conflict, string? ErrorMessage, TicketResponse? Result) UpdateStatus(int id, UpdateStatusRequest request)
    {
        if (!_tickets.TryGetValue(id, out var ticket))
        {
            return (false, false, null, null);
        }

        var validStatuses = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!validStatuses.Contains(request.Status))
        {
            return (true, true, $"Недопустимый статус '{request.Status}'. Разрешены только: New, InProgress, Closed, Cancelled.", null);
        }

        // Ключевое правило курса: нельзя переводить в InProgress без назначенного исполнителя (HTTP 409)
        if (request.Status == "InProgress" && ticket.AssigneeUserId == null)
        {
            return (true, true, "Переход в статус 'InProgress' невозможен: оператор не назначен (assigneeUserId is null).", null);
        }

        // Нельзя менять статус уже закрытого или отмененного талона
        if (ticket.Status is "Closed" or "Cancelled")
        {
            return (true, true, $"Изменение статуса невозможно: талон уже находится в терминальном статусе '{ticket.Status}'.", null);
        }

        ticket.Status = request.Status;
        ticket.UpdatedAt = DateTime.UtcNow;

        return (true, false, null, MapToResponse(ticket));
    }

    private static TicketResponse MapToResponse(Ticket ticket)
    {
        return new TicketResponse
        {
            Id = ticket.Id,
            Number = ticket.Number,
            Title = ticket.Title,
            SiteId = ticket.SiteId,
            Description = ticket.Description,
            Status = ticket.Status,
            AssigneeUserId = ticket.AssigneeUserId,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        };
    }
}
