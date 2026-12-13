using AddisEats.Api.Authorization;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.Hubs;

[Authorize]
public class OrderHub : Hub
{
    private readonly InMemoryStore _store;
    private readonly IAuthorizationService _auth;
    private readonly ILogger<OrderHub> _logger;

    public OrderHub(
        InMemoryStore store,
        IAuthorizationService auth,
        ILogger<OrderHub> logger)
    {
        _store = store;
        _auth = auth;
        _logger = logger;
    }

    public async Task Watch(int orderId)
    {
      //  var order = _store.Orders.FirstOrDefault(o => o.Id == orderId);
        var order = _store.Orders.GetValueOrDefault(orderId);
        if (order is null) return;

        var can = await _auth.AuthorizeAsync(Context.User!, order, OrderOperations.Read);
        if (!can.Succeeded)
            throw new HubException("Not permitted.");

        await Groups.AddToGroupAsync(Context.ConnectionId, HubConstants.OrderGroup(orderId));

        _logger.LogInformation(
            "Connection joined order group. ConnectionId={ConnectionId}, OrderId={OrderId}",
            Context.ConnectionId, orderId);
    }

    public override async Task OnConnectedAsync()
    {
        var correlationId = Context.GetHttpContext()?.TraceIdentifier ?? Context.ConnectionId;
        _logger.LogInformation(
            "SignalR client connected. ConnectionId={ConnectionId}, CorrelationId={CorrelationId}",
            Context.ConnectionId, correlationId);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation(
            "SignalR client disconnected. ConnectionId={ConnectionId}, Clean={Clean}",
            Context.ConnectionId, exception is null);

        await base.OnDisconnectedAsync(exception);
    }
}