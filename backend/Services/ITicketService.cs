using Backend.Dtos;

namespace Backend.Services;

public interface ITicketService
{
    string GetServiceStatus();
    IEnumerable<TicketResponse> GetAll();
    TicketResponse? GetById(int id);
    TicketResponse Create(CreateTicketRequest request, int creatorUserId);
    (bool Found, bool Conflict, string? ErrorMessage, TicketResponse? Result) Assign(int id, AssignTicketRequest request);
    (bool Found, bool Forbidden, bool Conflict, string? ErrorMessage, TicketResponse? Result) UpdateStatus(int id, UpdateStatusRequest request, int currentUserId, string currentUserRole);
}
