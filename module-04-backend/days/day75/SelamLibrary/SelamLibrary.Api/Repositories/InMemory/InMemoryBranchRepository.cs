using System.Collections.Concurrent;
using SelamLibrary.Api.Domain;

namespace SelamLibrary.Api.Repositories.InMemory;

public sealed class InMemoryBranchRepository : IBranchRepository
{
    private readonly ConcurrentDictionary<int, Branch> _items = new();

    public InMemoryBranchRepository()
    {
        foreach (var branch in Seed.Branches())
            _items[branch.Id] = branch;
    }

    public Task<Branch?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(_items.GetValueOrDefault(id));

    public Task<IReadOnlyList<Branch>> ListAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Branch>>(_items.Values.OrderBy(b => b.Id).ToList());
}