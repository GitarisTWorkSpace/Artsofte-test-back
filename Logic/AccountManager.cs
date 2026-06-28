using Domain.Entities;
using Domain.Models;
using Domain.Repositories;
using Domain.Results;
using Logic.Security;

namespace Logic;

public sealed class AccountManager
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public AccountManager(IUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    public async Task<(AccountResult Result, User? User)> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = NormalizeEmail(request.Email);
        var phone = request.Phone.Trim();

        if (await _users.GetByEmailAsync(normalizedEmail, cancellationToken) is not null)
            return (AccountResult.Failure("EmailAlreadyExists", "Пользователь с таким email уже зарегистрирован.", nameof(request.Email)), null);

        if (await _users.GetByPhoneAsync(phone, cancellationToken) is not null)
            return (AccountResult.Failure("PhoneAlreadyExists", "Пользователь с таким номером телефона уже зарегистрирован.", nameof(request.Phone)), null);

        var user = new User
        {
            FIO = request.FIO.Trim(),
            Phone = request.Phone.Trim(),
            Email = normalizedEmail,
            PasswordHash = _passwordHasher.Hash(request.Password),
            LastLogin = DateTime.MinValue
        };

        try
        {
            await _users.AddAsync(user, cancellationToken);
        }
        catch (UserAlreadyExistsException exception)
        {
            return (AccountResult.Failure(GetRegisteRequestException(exception.FieldName), exception.Message, exception.FieldName), null);
        }

        return (AccountResult.Success(), user);
    }

    public async Task<(AccountResult Result, User? User)> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByPhoneAsync(request.Phone.Trim(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            return (AccountResult.Failure("AuthorizationFailed", "Ошибка авторизации", nameof(request.Phone)), null);

        user.LastLogin = DateTime.UtcNow;
        await _users.UpdateAsync(user, cancellationToken);

        return (AccountResult.Success(), user);
    }

    public async Task<(AccountResult Result, UserInfoResponse? UserInfo)> GetMyInfoAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);

        if (user is null)
            return (AccountResult.Failure("UserNotFound", "Пользователь не найден."), null);

        return (AccountResult.Success(), new UserInfoResponse(user.FIO, user.Phone, user.Email, user.LastLogin));
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string GetRegisteRequestException(string fieldName) => fieldName switch
    {
        nameof(RegisterRequest.Email) => "EmailAlreadyExists",
        nameof(RegisterRequest.Phone) => "PhoneAlreadyExists",
        _ => "UserAlreadyExists"
    };
}
