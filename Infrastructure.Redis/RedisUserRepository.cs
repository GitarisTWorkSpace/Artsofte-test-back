using System.Text.Json;
using Domain.Entities;
using Domain.Repositories;
using StackExchange.Redis;

namespace Infrastructure.Redis;

public sealed class RedisUserRepository : IUserRepository
{
    private const string NextIdKey = "users:next-id";
    private readonly IDatabase _database;

    public RedisUserRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var value = await _database.StringGetAsync(UserKey(id));
        return value.HasValue ? JsonSerializer.Deserialize<User>(value.ToString()) : null;
    }

    public async Task<User?> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default)
    {
        var id = await _database.StringGetAsync(PhoneKey(phone));
        return id.HasValue && int.TryParse(id.ToString(), out var userId)
            ? await GetByIdAsync(userId, cancellationToken)
            : null;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var id = await _database.StringGetAsync(EmailKey(email));
        return id.HasValue && int.TryParse(id.ToString(), out var userId)
            ? await GetByIdAsync(userId, cancellationToken)
            : null;
    }
    // Атамарную регистрацию через редис не смог реализвать 
    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        var id = (int)await _database.StringIncrementAsync(NextIdKey);
        user.Id = id;

        var transaction = _database.CreateTransaction();
        _ = transaction.StringSetAsync(UserKey(id), JsonSerializer.Serialize(user));
        _ = transaction.StringSetAsync(PhoneKey(user.Phone), id);
        _ = transaction.StringSetAsync(EmailKey(user.Email), id);

        await transaction.ExecuteAsync();
    }

    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        await _database.StringSetAsync(UserKey(user.Id), JsonSerializer.Serialize(user));
    }

    private static string UserKey(int id) => $"users:{id}";

    private static string PhoneKey(string phone) => $"users:phone:{phone}";

    private static string EmailKey(string email) => $"users:email:{email.ToLowerInvariant()}";
}
