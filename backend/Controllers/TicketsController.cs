using Microsoft.AspNetCore.Mvc;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    // Внедрение зависимости через конструктор (DI), без ключевого слова new
    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Служебный эндпоинт проверки статуса сервиса талонов (заготовка под ЛР8)
    /// </summary>
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            status = "Ready",
            serviceStatus = _ticketService.GetServiceStatus(),
            note = "Полноценное создание и реестр талонов реализуются в ЛР8"
        });
    }
}
