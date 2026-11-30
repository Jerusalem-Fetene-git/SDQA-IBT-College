const decimal MaxTopUpAmount = 5000m;
const decimal ExtraBonusThreshold = 1000m;
const decimal ExtraBonusAmount = 20m;

Console.Write("Customer name: ");
string? nameInput = Console.ReadLine();
string name = string.IsNullOrWhiteSpace(nameInput) ? "Unknown" : nameInput.Trim();

Console.Write("Mobile network (Ethio Telecom or Safaricom): ");
string? networkInput = Console.ReadLine();
string network = string.IsNullOrWhiteSpace(networkInput) ? "Other" : networkInput.Trim();

Console.Write("Top-up amount in ETB: ");
string? amountInput = Console.ReadLine();

// Guard clause: reject non-numbers, zero/negative values, or amounts above 5,000 ETB
if (!decimal.TryParse(amountInput, out decimal amount) || amount <= 0m || amount > MaxTopUpAmount)
{
    Console.WriteLine("Error: Enter a valid numeric amount greater than 0 and up to 5,000 ETB.");
    return;
}

// Switch expression for network bonus rate (decimal throughout — never double)
decimal bonusRate = network.ToLowerInvariant() switch
{
    "ethio telecom" => 0.05m,
    "safaricom" => 0.03m,
    _ => 0m
};

decimal percentageBonus = amount * bonusRate;
decimal extraBonus = amount >= ExtraBonusThreshold ? ExtraBonusAmount : 0m;
decimal totalBonus = percentageBonus + extraBonus;
decimal finalCredit = amount + totalBonus;

Console.WriteLine();
Console.WriteLine("=========== TeleBirr Top-Up Receipt ===========");
Console.WriteLine($"Customer     : {name}");
Console.WriteLine($"Network      : {network}");
Console.WriteLine($"Amount       : {amount,10:N2} ETB");
Console.WriteLine($"Bonus        : {totalBonus,10:N2} ETB");
Console.WriteLine($"Final Credit : {finalCredit,10:N2} ETB");
Console.WriteLine("===============================================");