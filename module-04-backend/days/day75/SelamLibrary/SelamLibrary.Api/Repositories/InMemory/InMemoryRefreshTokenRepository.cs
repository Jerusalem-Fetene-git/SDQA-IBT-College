using System.Collections.Concurrent;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Repositories.InMemory;

public sealed class InMemoryRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly ConcurrentDictionary<string, RefreshToken> _tokens = new();

    public Task AddAsync(RefreshToken token, CancellationToken ct)
    {
        _tokens[token.Token] = token;
        return Task.CompletedTask;
    }

    public Task<RefreshToken?> GetAsync(string token, CancellationToken ct)
        => Task.FromResult(_tokens.GetValueOrDefault(token));

    public Task UpdateAsync(RefreshToken token, CancellationToken ct)
    {
        _tokens[token.Token] = token;
        return Task.CompletedTask;
    }
}