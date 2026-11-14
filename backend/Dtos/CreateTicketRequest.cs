using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

/// <summary>
/// Запрос на создание талона (клиент задает только пользовательские поля)
/// </summary>
public class CreateTicketRequest
{
    [Required(ErrorMessage = "Поле 'title' обязательно для заполнения.")]
    [StringLength(80, MinimumLength = 5, ErrorMessage = "Длина 'title' должна составлять от 5 до 80 символов.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'siteId' обязательно.")]
    [Range(1, int.MaxValue, ErrorMessage = "Поле 'siteId' должно быть целым положительным числом (> 0).")]
    public int SiteId { get; set; }

    [Required(ErrorMessage = "Поле 'description' обязательно для заполнения.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Длина 'description' должна составлять от 10 до 500 символов.")]
    public string Description { get; set; } = string.Empty;
}
