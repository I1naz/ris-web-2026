using Backend.Dtos;
using Backend.Models;

namespace Backend.Services;

public interface ITicketService
{
    string GetServiceStatus();
    IEnumerable<TicketResponse> GetAll();
    TicketResponse? GetById(int id);
    TicketResponse Create(CreateTicketRequest request);
    (bool Found, bool Conflict, string? ErrorMessage, TicketResponse? Result) Assign(int id, AssignTicketRequest request);
    (bool Found, bool Conflict, string? ErrorMessage, TicketResponse? Result) UpdateStatus(int id, UpdateStatusRequest request);
}
