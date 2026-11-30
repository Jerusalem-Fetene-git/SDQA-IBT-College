//namespace AddisEats.Menu;

//public class TenPercentDiscountPolicy.cs
//{

//}

namespace AddisEats.Menu.Discounts;

public class TenPercentDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal priceEtb)
        => priceEtb <= 0m ? 0m : priceEtb * 0.90m;
}