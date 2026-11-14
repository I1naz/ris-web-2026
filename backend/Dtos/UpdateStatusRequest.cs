using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

/// <summary>
/// Запрос на изменение статуса талона
/// </summary>
public class UpdateStatusRequest
{
    [Required(ErrorMessage = "Поле 'status' обязательно.")]
    public string Status { get; set; } = string.Empty;
}
