using AddisEats.Api.Models;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

public class OrderNotifier
{
    private readonly IHubContext<OrderHub> _hub;
    private readonly ILogger<OrderNotifier> _logger;

    public OrderNotifier(IHubContext<OrderHub> hub, ILogger<OrderNotifier> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public async Task StatusChangedAsync(
        int orderId,
        string status,
        long sequence,
        DateTime updatedAtUtc,
        string correlationId,
        CancellationToken ct)
    {
        var dto = new OrderStatusChangedDto(orderId, status, sequence, updatedAtUtc);

        await _hub.Clients
            .Group(HubConstants.OrderGroup(orderId))
            .SendAsync(HubConstants.OrderStatusChangedEvent, dto, ct);

        _logger.LogInformation(
            "Pushed OrderStatusChanged over SignalR. OrderId={OrderId}, Status={Status}, Sequence={Sequence}, CorrelationId={CorrelationId}",
            orderId, status, sequence, correlationId);
    }
}
