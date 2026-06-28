namespace Domain.Models;

public sealed record UserInfoResponse(string FIO, string Phone, string Email, DateTime LastLogin);
