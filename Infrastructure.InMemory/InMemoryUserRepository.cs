using Domain.Entities;
using Domain.Models;
using Domain.Repositories;

namespace Infrastructure.InMemory;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Lock _lock = new();
    private readonly List<User> _users = [];
    private int _nextId = 1;

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(Clone(_users.FirstOrDefault(user => user.Id == id)));
        }
    }

    public Task<User?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(Clone(_users.FirstOrDefault(user => user.Phone == phone)));
        }
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            return Task.FromResult(Clone(_users.FirstOrDefault(user => user.Email.Equals(email, StringComparison.OrdinalIgnoreCase))));
        }
    }

    public Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (_users.Any(existing => existing.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                throw new UserAlreadyExistsException(nameof(RegisterRequest.Email), "Пользователь с таким email уже зарегистрирован.");

            if (_users.Any(existing => existing.Phone == user.Phone))
                throw new UserAlreadyExistsException(nameof(RegisterRequest.Phone), "Пользователь с таким номером телефона уже зарегистрирован.");

            var copy = Clone(user) ?? throw new ArgumentNullException(nameof(user));
            copy.Id = _nextId++;
            user.Id = copy.Id;
            _users.Add(copy);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var index = _users.FindIndex(existing => existing.Id == user.Id);
            if (index >= 0)
            {
                _users[index] = Clone(user)!;
            }
        }

        return Task.CompletedTask;
    }

    private static User? Clone(User? user)
    {
        if (user is null)
            return null;

        return new User
        {
            Id = user.Id,
            FIO = user.FIO,
            Phone = user.Phone,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            LastLogin = user.LastLogin
        };
    }
}
