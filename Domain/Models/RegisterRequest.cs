using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public sealed class RegisterRequest
{
    [Required(ErrorMessage = "Укажите ФИО.")]
    [StringLength(250, ErrorMessage = "ФИО не должно быть длиннее 250 символов.")]
    public string FIO { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите номер телефона.")]
    [Domain.Validation.Phone]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите email.")]
    [StringLength(150, ErrorMessage = "Email не должен быть длиннее 150 символов.")]
    [EmailAddress(ErrorMessage = "Укажите корректный email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите пароль.")]
    [StringLength(20, ErrorMessage = "Пароль не должен быть длиннее 20 символов.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Подтвердите пароль.")]
    [StringLength(20, ErrorMessage = "Подтверждение пароля не должно быть длиннее 20 символов.")]
    [Compare(nameof(Password), ErrorMessage = "Подтверждение пароля должно совпадать с паролем.")]
    public string PasswordConfirm { get; set; } = string.Empty;
}
