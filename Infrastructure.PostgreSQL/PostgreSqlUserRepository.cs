using Domain.Entities;
using Domain.Models;
using Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.PostgreSQL;

public sealed class PostgreSqlUserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public PostgreSqlUserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dbContext.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default) =>
        _dbContext.Users.FirstOrDefaultAsync(user => user.Phone == phone, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _dbContext.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Add(user);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (TryGetUniqueViolation(exception, out var fieldName, out var message))
        {
            _dbContext.Entry(user).State = EntityState.Detached;
            throw new UserAlreadyExistsException(fieldName, message);
        }
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static bool TryGetUniqueViolation(DbUpdateException exception, out string fieldName, out string message)
    {
        fieldName = string.Empty;
        message = string.Empty;

        if (exception.InnerException is not PostgresException postgresException ||
            postgresException.SqlState != PostgresErrorCodes.UniqueViolation)
            return false;

        (fieldName, message) = postgresException.ConstraintName switch
        {
            "IX_Users_Email" => (nameof(RegisterRequest.Email), "Пользователь с таким email уже зарегистрирован."),
            "IX_Users_Phone" => (nameof(RegisterRequest.Phone), "Пользователь с таким номером телефона уже зарегистрирован."),
            _ => (string.Empty, "Пользователь уже зарегистрирован.")
        };

        return true;
    }
}
