using AddisEats.Api.Common;
using AddisEats.Api.Models.Domain;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class InMemoryOrderService : IOrderService
{
    private const decimal DeliveryFeeEtb = 50.00m;
    private const decimal MinimumOrderSubtotalEtb = 100.00m;

    private readonly List<Restaurant> _restaurants =
    [
        new Restaurant { Id = 14, Name = "Bole Injera House", IsOpen = true },
        new Restaurant { Id = 15, Name = "Piassa Coffee & Grill", IsOpen = false }
    ];

    private readonly List<MenuItem> _menuItems =
    [
        new MenuItem { Id = 7, RestaurantId = 14, Name = "Special Tibs", PriceEtb = 350.00m },
        new MenuItem { Id = 8, RestaurantId = 14, Name = "Shiro Wat", PriceEtb = 180.00m },
        new MenuItem { Id = 9, RestaurantId = 14, Name = "Sparkling Water", PriceEtb = 40.00m },
        new MenuItem { Id = 99, RestaurantId = 15, Name = "Kitfo", PriceEtb = 420.00m }
    ];

    private readonly List<Order> _orders = new();
    private int _nextOrderId = 1;
    private int _nextMenuItemId = 100;

    public Result<Order> Place(CreateOrderRequest request)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == request.RestaurantId);
        if (restaurant is null)
        {
            return Result<Order>.Fail(
                ErrorCodes.RestaurantNotFound,
                $"Restaurant {request.RestaurantId} was not found.",
                StatusCodes.Status404NotFound);
        }

        if (!restaurant.IsOpen)
        {
            return Result<Order>.Fail(
                ErrorCodes.RestaurantClosed,
                "This restaurant is closed.",
                StatusCodes.Status409Conflict);
        }

        var lines = new List<OrderLine>();
        decimal subtotal = 0m;

        foreach (var itemReq in request.Items)
        {
            var menuItem = _menuItems.FirstOrDefault(m =>
                m.Id == itemReq.MenuItemId && m.RestaurantId == restaurant.Id);

            if (menuItem is null)
            {
                return Result<Order>.Fail(
                    ErrorCodes.AmountInvalid,
                    $"Menu item {itemReq.MenuItemId} does not belong to restaurant {restaurant.Id}.",
                    StatusCodes.Status422UnprocessableEntity);
            }

            subtotal += menuItem.PriceEtb * itemReq.Qty;
            lines.Add(new OrderLine
            {
                MenuItemId = menuItem.Id,
                ItemName = menuItem.Name,
                Qty = itemReq.Qty,
                UnitPriceEtb = menuItem.PriceEtb
            });
        }

        if (subtotal < MinimumOrderSubtotalEtb)
        {
            return Result<Order>.Fail(
                ErrorCodes.AmountInvalid,
                $"Order subtotal must be at least {MinimumOrderSubtotalEtb:0.00} ETB.",
                StatusCodes.Status422UnprocessableEntity);
        }

        var order = new Order
        {
            Id = _nextOrderId++,
            RestaurantId = restaurant.Id,
            Area = request.Area.Trim(),
            Phone = NormalizePhone(request.Phone),
            SubtotalEtb = subtotal,
            DeliveryFeeEtb = DeliveryFeeEtb,
            TotalEtb = subtotal + DeliveryFeeEtb,
            IsScheduled = request.IsScheduled,
            ScheduledFor = request.ScheduledFor,
            Lines = lines
        };

        _orders.Add(order);
        return Result<Order>.Ok(order);
    }

    public Result<Order> GetById(int id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return Result<Order>.Fail(
                ErrorCodes.RestaurantNotFound,
                $"Order {id} was not found.",
                StatusCodes.Status404NotFound);
        }

        return Result<Order>.Ok(order);
    }

    public Result<MenuItem> AddMenuItem(int restaurantId, CreateMenuItemRequest request)
    {
        var restaurant = _restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null)
        {
            return Result<MenuItem>.Fail(
                ErrorCodes.RestaurantNotFound,
                $"Restaurant {restaurantId} was not found.",
                StatusCodes.Status404NotFound);
        }

        var item = new MenuItem
        {
            Id = _nextMenuItemId++,
            RestaurantId = restaurantId,
            Name = request.Name.Trim(),
            PriceEtb = request.PriceEtb
        };

        _menuItems.Add(item);
        return Result<MenuItem>.Ok(item);
    }

    private static string NormalizePhone(string phone)
        => phone.StartsWith("+251", StringComparison.Ordinal)
            ? "0" + phone[4..]
            : phone;
}