//namespace AddisEats.Api;

//public class OrderService.cs
//{

//}


using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public class OrderService : IOrderService
{
    private static readonly List<Order> _orders = new();
    private static int _nextId = 1;
    private static readonly object _lock = new();

    public Order Place(CreateOrderRequest req)
    {
        decimal fee = req.Area.Trim() switch
        {
            "Bole" => 50m,
            "Kazanchis" => 60m,
            "Piassa" => 70m,
            _ => 80m
        };

        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextId++,
                RestaurantId = req.RestaurantId,
                Area = req.Area.Trim(),
                Qty = req.Qty,
                DeliveryFeeEtb = fee,
                Status = OrderStatus.Placed,
                DeliveryNote = string.IsNullOrWhiteSpace(req.DeliveryNote) ? null : req.DeliveryNote.Trim(),
                PlacedOnUtc = DateTime.UtcNow
            };

            _orders.Add(order);
            return order;
        }
    }

    public Order? GetById(int id)
    {
        lock (_lock)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }
    }
}