//namespace AddisEats.Api;

//public class IOrderService.cs
//{

//}

using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IOrderService
{
    Order Place(CreateOrderRequest req, decimal deliveryFeeEtb);
    Order? GetById(int id);
    Order? UpdateStatus(int id, OrderStatus status);
    bool Delete(int id);
}