using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Repositories.InMemory;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly ConcurrentDictionary<int, User> _items = new();
    private int _nextId;

    public InMemoryUserRepository(IPasswordHasher<User> hasher)
    {
        foreach (var user in Seed.Users(hasher))
        {
            _items[user.Id] = user;
            if (user.Id > _nextId) _nextId = user.Id;
        }
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(_items.GetValueOrDefault(id));

    public Task<User?> GetByPhoneAsync(string phone, CancellationToken ct)
        => Task.FromResult(_items.Values.FirstOrDefault(u => u.Phone == phone));

    public Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct)
        => Task.FromResult(_items.Values.Any(u => u.Phone == phone));

    public Task<User> AddAsync(User user, CancellationToken ct)
    {
        var created = new User
        {
            Id = Interlocked.Increment(ref _nextId),
            Phone = user.Phone,
            FullName = user.FullName,
            Role = user.Role,
            PasswordHash = user.PasswordHash,
            CreatedUtc = user.CreatedUtc
        };
        _items[created.Id] = created;
        return Task.FromResult(created);
    }
}