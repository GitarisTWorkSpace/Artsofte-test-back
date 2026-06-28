namespace Domain.Entities;

public sealed class User
{
    public int Id { get; set; }

    public string FIO { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime LastLogin { get; set; }
}
