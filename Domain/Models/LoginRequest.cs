using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "Укажите номер телефона.")]
    [Domain.Validation.Phone]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите пароль.")]
    [StringLength(20, ErrorMessage = "Пароль не должен быть длиннее 20 символов.")]
    public string Password { get; set; } = string.Empty;
}
