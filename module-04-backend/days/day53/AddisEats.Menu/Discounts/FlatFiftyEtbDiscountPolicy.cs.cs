//namespace AddisEats.Menu;

//public class FlatFiftyEtbDiscountPolicy.cs
//{

//}

namespace AddisEats.Menu.Discounts;

public class FlatFiftyEtbDiscountPolicy : IDiscountPolicy
{
    public decimal Apply(decimal priceEtb)
        => priceEtb <= 50m ? 0m : priceEtb - 50m;
}