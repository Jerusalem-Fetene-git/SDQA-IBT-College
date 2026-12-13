using AddisEats.Api.Services;
using AddisEats.Api.Storage;

namespace AddisEats.Api.Jobs;

public class OrphanedFileSweeper : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly InMemoryStore _store;
    private readonly ILogger<OrphanedFileSweeper> _logger;

    public OrphanedFileSweeper(
        IServiceScopeFactory scopes,
        InMemoryStore store,
        ILogger<OrphanedFileSweeper> logger)
    {
        _scopes = scopes;
        _store = store;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SweepAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Orphaned file sweep failed.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task SweepAsync(CancellationToken stoppingToken)
    {
        await using var scope = _scopes.CreateAsyncScope();
        var storage = scope.ServiceProvider.GetRequiredService<IFileStorage>();

        var referenced = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var restaurant in _store.Restaurants.Values)
        {
            foreach (var item in restaurant.MenuItems)
            {
                if (!string.IsNullOrWhiteSpace(item.Photo?.StoredName))
                    referenced.Add(item.Photo.StoredName);
            }
        }
        foreach (var order in _store.Orders.Values)
        {
            if (!string.IsNullOrWhiteSpace(order.ConfirmationPhoto?.StoredName))
                referenced.Add(order.ConfirmationPhoto.StoredName);
        }

        var files = await storage.ListFilesAsync(stoppingToken);
        var deletedCount = 0;

        foreach (var file in files)
        {
            if (stoppingToken.IsCancellationRequested) break;

            // Leave very recent files (< 5 min) in case an upload is still attaching to its entity
            var isOldEnough = DateTime.UtcNow - file.CreatedAtUtc > TimeSpan.FromMinutes(5);
            if (isOldEnough && !referenced.Contains(file.StoredName))
            {
                await storage.DeleteAsync(file.StoredName, stoppingToken);
                deletedCount++;
            }
        }

        _logger.LogInformation("Orphaned file sweep completed. DeletedCount={DeletedCount}", deletedCount);
    }
}