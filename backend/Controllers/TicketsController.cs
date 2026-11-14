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
    /// Получить список всех талонов очереди
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TicketResponse>), StatusCodes.Status200OK)]
    public IActionResult GetAll()
    {
        var tickets = _ticketService.GetAll();
        return Ok(tickets); // Пустой список возвращает 200 OK и []
    }

    /// <summary>
    /// Получить один талон по первичному ключу ID
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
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
    /// Создать новый талон (статус всегда New, id и number формируются сервером)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status201Created)]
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
            var created = _ticketService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            // Безопасное логирование на сервере без передачи stack trace клиенту (Требование ЛР8, Шаг H)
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
    /// Назначить исполнителя/окно (PATCH /api/tickets/{id}/assignee)
    /// </summary>
    [HttpPatch("{id:int}/assignee")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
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
    /// Изменить статус талона (PATCH /api/tickets/{id}/status)
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public IActionResult UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (found, conflict, errorMessage, result) = _ticketService.UpdateStatus(id, request);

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
}
