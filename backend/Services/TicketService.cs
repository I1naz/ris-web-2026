using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Dtos;
using Backend.Models;
using Backend.Services;

namespace Backend.Services;

public class TicketService : ITicketService
{
    private readonly AppDbContext _db;
    private readonly ILogger<TicketService> _logger;

    public TicketService(AppDbContext db, ILogger<TicketService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public string GetServiceStatus() => "TicketService is operational (PostgreSQL with EF Core & RBAC)";

    public IEnumerable<TicketResponse> GetAll()
    {
        return _db.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.Id)
            .Select(t => new TicketResponse
            {
                Id = t.Id,
                Number = t.Number,
                Title = t.Title,
                SiteId = t.SiteId,
                Description = t.Description,
                Status = t.Status,
                AssigneeUserId = t.AssigneeUserId,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToList();
    }

    public TicketResponse? GetById(int id)
    {
        var ticket = _db.Tickets.AsNoTracking().FirstOrDefault(t => t.Id == id);
        if (ticket == null) return null;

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

    public TicketResponse Create(CreateTicketRequest request, int creatorUserId)
    {
        EnsureSeedData();

        var ticket = new Ticket
        {
            Title = request.Title.Trim(),
            SiteId = request.SiteId,
            Description = request.Description.Trim(),
            Status = "New",
            CreatedByUserId = creatorUserId > 0 ? creatorUserId : 1,
            AssigneeUserId = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _db.Tickets.Add(ticket);
        _db.SaveChanges();

        ticket.Number = $"TKT-2026-{ticket.Id:D4}";
        _db.SaveChanges();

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

    public (bool Found, bool Conflict, string? ErrorMessage, TicketResponse? Result) Assign(int id, AssignTicketRequest request)
    {
        var ticket = _db.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return (false, false, null, null);
        }

        if (ticket.Status is "Closed" or "Cancelled")
        {
            return (true, true, $"Нельзя назначить оператора: талон находится в финальном статусе '{ticket.Status}'.", null);
        }

        ticket.AssigneeUserId = request.AssigneeUserId;
        ticket.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();

        return (true, false, null, new TicketResponse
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
        });
    }

    public (bool Found, bool Forbidden, bool Conflict, string? ErrorMessage, TicketResponse? Result) UpdateStatus(
        int id, 
        UpdateStatusRequest request, 
        int currentUserId, 
        string currentUserRole)
    {
        var ticket = _db.Tickets.FirstOrDefault(t => t.Id == id);
        if (ticket == null)
        {
            return (false, false, false, null, null);
        }

        // Проверка прав по матрице ролей (ЛР11, Шаг F методички):
        // Если текущий пользователь - Оператор (Operator), он может менять статус ТОЛЬКО СВОЕЙ назначенной заявки!
        if (currentUserRole == "Operator" && ticket.AssigneeUserId != currentUserId)
        {
            return (true, true, false, "Доступ запрещен (403 Forbidden): оператор не имеет права менять статус чужого талона.", null);
        }

        var validStatuses = new[] { "New", "InProgress", "Closed", "Cancelled" };
        if (!validStatuses.Contains(request.Status))
        {
            return (true, false, true, $"Недопустимый статус '{request.Status}'.", null);
        }

        if (request.Status == "InProgress" && ticket.AssigneeUserId == null)
        {
            return (true, false, true, "Переход в статус 'InProgress' невозможен: оператор не назначен (assigneeUserId is null).", null);
        }

        if (ticket.Status is "Closed" or "Cancelled")
        {
            return (true, false, true, $"Изменение статуса невозможно: талон уже находится в терминальном статусе '{ticket.Status}'.", null);
        }

        ticket.Status = request.Status;
        ticket.UpdatedAt = DateTime.UtcNow;
        _db.SaveChanges();

        return (true, false, false, null, new TicketResponse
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
        });
    }

    private void EnsureSeedData()
    {
        if (!_db.Users.Any())
        {
            var hasher = new PasswordHasher<User>();
            var registrar = new User
            {
                Id = 1,
                Login = "kiosk_admin",
                FullName = "Администратор зала МФЦ",
                Role = "Registrar",
                IsActive = true
            };
            registrar.PasswordHash = hasher.HashPassword(registrar, "Registrar2026!");

            var operator1 = new User
            {
                Id = 2,
                Login = "operator_01",
                FullName = "Каримов Рустем Рашидович",
                Role = "Operator",
                WindowNumber = 3,
                IsActive = true
            };
            operator1.PasswordHash = hasher.HashPassword(operator1, "Operator2026!");

            var operator2 = new User
            {
                Id = 3,
                Login = "operator_02",
                FullName = "Фахрутдинова Лилия Ильдаровна",
                Role = "Operator",
                WindowNumber = 5,
                IsActive = true
            };
            operator2.PasswordHash = hasher.HashPassword(operator2, "Operator2026!");

            _db.Users.AddRange(registrar, operator1, operator2);
            _db.SaveChanges();
        }

        if (!_db.Services.Any())
        {
            _db.Services.Add(new Service
            {
                Id = 1,
                Code = "SRV-PASSPORT",
                Name = "Выдача и замена паспорта гражданина РФ",
                Category = "Миграционный учет",
                StandardDurationMinutes = 20
            });
            _db.Services.Add(new Service
            {
                Id = 2,
                Code = "SRV-DRIVER",
                Name = "Замена национального водительского удостоверения",
                Category = "МВД России",
                StandardDurationMinutes = 20
            });
            _db.SaveChanges();
        }
    }
}
