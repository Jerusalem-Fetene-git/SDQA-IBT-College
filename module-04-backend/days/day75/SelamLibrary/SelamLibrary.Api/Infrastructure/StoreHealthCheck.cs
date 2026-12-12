using Microsoft.Extensions.Diagnostics.HealthChecks;
using SelamLibrary.Api.Repositories;

namespace SelamLibrary.Api.Infrastructure;

public sealed class StoreHealthCheck : IHealthCheck
{
    private readonly IBranchRepository _branches;

    public StoreHealthCheck(IBranchRepository branches)
    {
        _branches = branches;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var list = await _branches.ListAsync(cancellationToken);
        return list.Count > 0
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Store is unseeded.");
    }
}