using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

/// <summary>
/// Запрос на назначение оператора (окна приема)
/// </summary>
public class AssignTicketRequest
{
    [Required(ErrorMessage = "Поле 'assigneeUserId' обязательно.")]
    [Range(1, int.MaxValue, ErrorMessage = "Поле 'assigneeUserId' должно быть целым положительным числом (> 0).")]
    public int AssigneeUserId { get; set; }
}
