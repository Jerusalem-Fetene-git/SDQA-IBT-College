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

    public Order Place(CreateOrderRequest req, decimal deliveryFeeEtb)
    {
        lock (_lock)
        {
            var order = new Order
            {
                Id = _nextId++,
                RestaurantId = req.RestaurantId,
                Area = req.Area.Trim(),
                Qty = req.Qty,
                DeliveryFeeEtb = deliveryFeeEtb,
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

    public Order? UpdateStatus(int id, OrderStatus status)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return null;

            order.Status = status;
            return order;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var order = _orders.FirstOrDefault(o => o.Id == id);
            if (order is null)
                return false;

            _orders.Remove(order);
            return true;
        }
    }
}