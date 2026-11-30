//namespace AddisEats.Menu;

//public class IDiscountPolicy.cs
//{

//}

namespace AddisEats.Menu.Discounts;

public interface IDiscountPolicy
{
    decimal Apply(decimal priceEtb);
}