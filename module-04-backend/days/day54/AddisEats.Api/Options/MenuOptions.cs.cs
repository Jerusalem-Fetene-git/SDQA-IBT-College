//namespace AddisEats.Api;

//public class MenuOptions.cs
//{

//}

namespace AddisEats.Api.Options;

public class MenuOptions
{
    public int DefaultPageSize { get; set; } = 10;
    public decimal MaxPriceEtb { get; set; } = 500m;
}
