using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Dtos;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    /// <summary>
    /// Получить список всех талонов очереди (доступно авторизованным сотрудникам)
    /// </summary>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<TicketResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetAll()
    {
        var tickets = _ticketService.GetAll();
        return Ok(tickets);
    }

    /// <summary>
    /// Получить один талон по первичному ключу ID
    /// </summary>
    [HttpGet("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        var ticket = _ticketService.GetById(id);
        if (ticket == null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Талон не найден",
                Detail = $"Талон с идентификатором id={id} не существует в системе."
            });
        }

        return Ok(ticket);
    }

    /// <summary>
    /// Создать новый талон (доступно только роли Registrar / Kiosk)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Registrar,Manager")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public IActionResult Create([FromBody] CreateTicketRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdStr, out var creatorUserId);

            var created = _ticketService.Create(request, creatorUserId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError("CreateTicket failed; siteId={SiteId}; error={ErrorType}", request.SiteId, ex.GetType().Name);

            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Внутренняя ошибка сервера",
                Detail = "Не удалось завершить создание талона. Обратитесь к администратору системы."
            });
        }
    }

    /// <summary>
    /// Назначить исполнителя/окно (доступно только регистраторам и менеджерам зала)
    /// </summary>
    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "Registrar,Manager")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult Assign(int id, [FromBody] AssignTicketRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (found, conflict, errorMessage, result) = _ticketService.Assign(id, request);

        if (!found)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Талон не найден",
                Detail = $"Талон с id={id} не найден."
            });
        }

        if (conflict)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Конфликт бизнес-процесса",
                Detail = errorMessage
            });
        }

        return Ok(result);
    }

    /// <summary>
    /// Изменить статус талона (Оператор может менять статус только назначенного ему талона!)
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Operator,Manager,Registrar")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(userIdStr, out var currentUserId);
        var currentUserRole = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var (found, forbidden, conflict, errorMessage, result) = _ticketService.UpdateStatus(
            id, 
            request, 
            currentUserId, 
            currentUserRole);

        if (!found)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Талон не найден",
                Detail = $"Талон с id={id} не найден."
            });
        }

        if (forbidden)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "Доступ запрещен",
                Detail = errorMessage
            });
        }

        if (conflict)
        {
            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Конфликт бизнес-процесса",
                Detail = errorMessage
            });
        }

        return Ok(result);
    }
}
