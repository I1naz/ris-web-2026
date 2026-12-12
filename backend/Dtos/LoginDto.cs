using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

public class LoginRequest
{
    [Required(ErrorMessage = "Поле 'login' обязательно.")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'password' обязательно.")]
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? WindowNumber { get; set; }
}
