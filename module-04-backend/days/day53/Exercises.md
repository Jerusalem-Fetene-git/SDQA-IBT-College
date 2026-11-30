# Module 4 · Day 53 — Language Fundamentals II (Exercises)

> **Track:** .NET (C#) · Module 4 — Backend Track  
> **Target Framework:** `net8.0`  
> **Git Workflow Note:** Push each exercise to GitHub as a separate commit.

---

## Table of Contents
1. [Exercise 1 — `DeliveryFee` with Optional & Named Parameters](#exercise-1--deliveryfee-with-optional--named-parameters)
2. [Exercise 2 — Method Overloading & `CS0111` Error](#exercise-2--method-overloading--cs0111-error)
3. [Exercise 3 — `Restaurant` Class (`init`, `set`, Computed Property)](#exercise-3--restaurant-class-init-set-computed-property)
4. [Exercise 4 — `record Customer` vs. `class Customer` Equality](#exercise-4--record-customer-vs-class-customer-equality)
5. [Exercise 5 — LINQ Queries on `List<Order>`](#exercise-5--linq-queries-on-listorder)
6. [Exercise 6 — `IDiscountPolicy` Interface & Polymorphism](#exercise-6--idiscountpolicy-interface--polymorphism)
7. [Exercise 7 — `ArgumentException` & `try / catch / finally`](#exercise-7--argumentexception--try--catch--finally)
8. [Exercise 8 — Organising into `namespace AddisEats.Catalog`](#exercise-8--organising-into-namespace-addiseatscatalog)

---

## Exercise 1 — `DeliveryFee` with Optional & Named Parameters

```csharp
decimal DeliveryFee(string area, bool isVip = false) =>
    isVip
        ? 0m
        : area switch
        {
            "Bole" => 50m,
            "Piassa" => 65m,
            "Kazanchis" => 60m,
            _ => 80m
        };

// 1. Positional call
decimal positionalFee = DeliveryFee("Bole", true);

// 2. Named argument
decimal namedFee = DeliveryFee("Piassa", isVip: false);

// 3. Relying on the default (isVip = false)
decimal defaultFee = DeliveryFee("Kazanchis");

Console.WriteLine($"Positional (VIP): {positionalFee:N2} ETB");
Console.WriteLine($"Named (not VIP):  {namedFee:N2} ETB");
Console.WriteLine($"Default:          {defaultFee:N2} ETB");
```

### Sample Output
```text
Positional (VIP): 0.00 ETB
Named (not VIP):  65.00 ETB
Default:          60.00 ETB
```

---

## Exercise 2 — Method Overloading & `CS0111` Error

*(Note: In C#, local functions inside top-level statements cannot be overloaded, so `Describe` is placed inside a static class.)*

```csharp
Describer.Describe(91);
Describer.Describe("Yod Abyssinia");
Describer.Describe(480.50m);

public static class Describer
{
    public static void Describe(int value) =>
        Console.WriteLine($"Chosen int overload: {value}");

    public static void Describe(string value) =>
        Console.WriteLine($"Chosen string overload: {value}");

    public static void Describe(decimal value) =>
        Console.WriteLine($"Chosen decimal overload: {value}");

    // Adding a fourth differing only by return type causes a compile error:
    // public static string Describe(int value) => $"int: {value}";
}
```

### Recorded Compiler Error
Uncommenting the fourth overload produces:
```text
error CS0111: Type 'Describer' already defines a member called 'Describe' with the same parameter types
```
*(A method signature in C# consists of the method name and parameter types only — the return type is not part of the signature.)*

---

## Exercise 3 — `Restaurant` Class (`init`, `set`, Computed Property)

```csharp
var restaurant = new Restaurant
{
    Id = 14,
    Name = "Yod Abyssinia",
    Area = "Bole"
};

Console.WriteLine($"Initial: {restaurant.DisplayName}");

// Prove Name is settable and DisplayName stays current
restaurant.Name = "Yod Abyssinia Traditional";
Console.WriteLine($"Updated: {restaurant.DisplayName}");

// Prove Id is init-only (compile error if uncommented):
// restaurant.Id = 99;
// error CS8852: Init-only property or indexer 'Restaurant.Id' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.

// Prove DisplayName is read-only (compile error if uncommented):
// restaurant.DisplayName = "Other";
// error CS0200: Property or indexer 'Restaurant.DisplayName' cannot be assigned to -- it is read only

public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";
    public string DisplayName => $"{Name} ({Area})";
}
```

### Sample Output
```text
Initial: Yod Abyssinia (Bole)
Updated: Yod Abyssinia Traditional (Bole)
```

---

## Exercise 4 — `record Customer` vs. `class Customer` Equality

```csharp
// 1. As a record
var rec1 = new CustomerRecord("Almaz Bekele", "+251911223344");
var rec2 = new CustomerRecord("Almaz Bekele", "+251911223344");
Console.WriteLine($"Record equality: {rec1 == rec2}"); // True

// 2. Converted to a class
var cls1 = new CustomerClass("Almaz Bekele", "+251911223344");
var cls2 = new CustomerClass("Almaz Bekele", "+251911223344");
Console.WriteLine($"Class equality:  {cls1 == cls2}"); // False

public record CustomerRecord(string Name, string PhoneNumber);

public class CustomerClass
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }

    public CustomerClass(string name, string phoneNumber)
    {
        Name = name;
        PhoneNumber = phoneNumber;
    }
}
```

### Explanation
A `record` uses **value equality** (two instances are equal when all their property values match), whereas a `class` uses **reference equality** (two instances are only equal if both variables point to the exact same object in memory).

---

## Exercise 5 — LINQ Queries on `List<Order>`

```csharp
var orders = new List<Order>
{
    new(1, "Almaz Bekele", "Bole", 620m, new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc)),
    new(2, "Dawit Tesfaye", "Kazanchis", 450m, new DateTime(2026, 11, 20, 14, 0, 0, DateTimeKind.Utc)),
    new(3, "Selamawit Girma", "Bole", 310m, new DateTime(2026, 11, 21, 10, 0, 0, DateTimeKind.Utc)),
    new(4, "Bereket Tadesse", "Kazanchis", 890m, new DateTime(2026, 11, 21, 18, 0, 0, DateTimeKind.Utc)),
    new(5, "Hanna Alemu", "Bole", 1250m, new DateTime(2026, 11, 22, 11, 0, 0, DateTimeKind.Utc))
};

// 1. Orders in Bole over 500 ETB
var boleOver500 = orders
    .Where(o => o.Area == "Bole" && o.Subtotal > 500m)
    .ToList();

// 2. Every customer name sorted alphabetically
var sortedCustomerNames = orders
    .Select(o => o.CustomerName)
    .OrderBy(name => name)
    .ToList();

// 3. Total ETB revenue for Kazanchis
decimal kazanchisRevenue = orders
    .Where(o => o.Area == "Kazanchis")
    .Sum(o => o.Subtotal);

// 4. Page 3 at 10 per page, newest first
var page3 = orders
    .OrderByDescending(o => o.PlacedOn)
    .Skip(20)
    .Take(10)
    .ToList();

public record Order(int Id, string CustomerName, string Area, decimal Subtotal, DateTime PlacedOn);
```

---

## Exercise 6 — `IDiscountPolicy` Interface & Polymorphism

```csharp
decimal subtotal = 400m;

IDiscountPolicy tenPercent = new TenPercentDiscount();
IDiscountPolicy fiftyOff = new FlatFiftyEtbDiscount();
IDiscountPolicy vipTwentyPercent = new TwentyPercentVipDiscount(); // Added without modifying PricingService

Console.WriteLine($"10% off 400 ETB:    {PricingService.FinalTotal(subtotal, tenPercent):N2} ETB");
Console.WriteLine($"50 ETB off 400 ETB: {PricingService.FinalTotal(subtotal, fiftyOff):N2} ETB");
Console.WriteLine($"20% VIP off 400 ETB:{PricingService.FinalTotal(subtotal, vipTwentyPercent):N2} ETB");

public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}

public class TenPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}

public class FlatFiftyEtbDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 50m);
}

// Third policy added with zero changes to PricingService
public class TwentyPercentVipDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}

public static class PricingService
{
    public static decimal FinalTotal(decimal amount, IDiscountPolicy policy) =>
        policy.Apply(amount);
}
```

### Sample Output
```text
10% off 400 ETB:    360.00 ETB
50 ETB off 400 ETB: 350.00 ETB
20% VIP off 400 ETB:320.00 ETB
```

---

## Exercise 7 — `ArgumentException` & `try / catch / finally`

```csharp
TestPayment(320m);
TestPayment(-50m);

static void TestPayment(decimal amountEtb)
{
    Console.WriteLine($"--- Testing {amountEtb} ETB ---");
    try
    {
        PaymentValidator.ValidateEtbAmount(amountEtb);
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Caught ArgumentException: {ex.Message}");
    }
    finally
    {
        Console.WriteLine("Finally block ran.");
    }
}

public static class PaymentValidator
{
    public static void ValidateEtbAmount(decimal amountEtb)
    {
        if (amountEtb <= 0m)
        {
            throw new ArgumentException("ETB amount must be greater than zero.", nameof(amountEtb));
        }

        Console.WriteLine($"Valid payment: {amountEtb:N2} ETB");
    }
}
```

### Sample Output (Proves `finally` Always Runs)
```text
--- Testing 320 ETB ---
Valid payment: 320.00 ETB
Finally block ran.
--- Testing -50 ETB ---
Caught ArgumentException: ETB amount must be greater than zero. (Parameter 'amountEtb')
Finally block ran.
```

---

## Exercise 8 — Organising into `namespace AddisEats.Catalog`

Each type from Exercises 3–7 is placed in its own `.cs` file inside the `AddisEats.Catalog` namespace using file-scoped namespace syntax:

### Project Structure
```text
AddisEats.Catalog/
├── AddisEats.Catalog.csproj
├── Program.cs
├── Restaurant.cs
├── Customer.cs
├── Order.cs
├── IDiscountPolicy.cs
├── TenPercentDiscount.cs
├── FlatFiftyEtbDiscount.cs
├── TwentyPercentVipDiscount.cs
├── PricingService.cs
└── PaymentValidator.cs
```

### Representative File Contents

**`Restaurant.cs`**
```csharp
namespace AddisEats.Catalog;

public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; set; } = "";
    public string Area { get; set; } = "";
    public string DisplayName => $"{Name} ({Area})";
}
```

**`Customer.cs`**
```csharp
namespace AddisEats.Catalog;

public record Customer(string Name, string PhoneNumber);
```

**`Order.cs`**
```csharp
namespace AddisEats.Catalog;

public record Order(int Id, string CustomerName, string Area, decimal Subtotal, DateTime PlacedOn);
```

**`IDiscountPolicy.cs`**
```csharp
namespace AddisEats.Catalog;

public interface IDiscountPolicy
{
    decimal Apply(decimal amount);
}
```

**`TenPercentDiscount.cs`**
```csharp
namespace AddisEats.Catalog;

public class TenPercentDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.90m;
}
```

**`FlatFiftyEtbDiscount.cs`**
```csharp
namespace AddisEats.Catalog;

public class FlatFiftyEtbDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => Math.Max(0m, amount - 50m);
}
```

**`TwentyPercentVipDiscount.cs`**
```csharp
namespace AddisEats.Catalog;

public class TwentyPercentVipDiscount : IDiscountPolicy
{
    public decimal Apply(decimal amount) => amount * 0.80m;
}
```

**`PricingService.cs`**
```csharp
namespace AddisEats.Catalog;

public static class PricingService
{
    public static decimal FinalTotal(decimal amount, IDiscountPolicy policy) =>
        policy.Apply(amount);
}
```

**`PaymentValidator.cs`**
```csharp
namespace AddisEats.Catalog;

public static class PaymentValidator
{
    public static void ValidateEtbAmount(decimal amountEtb)
    {
        if (amountEtb <= 0m)
        {
            throw new ArgumentException("ETB amount must be greater than zero.", nameof(amountEtb));
        }

        Console.WriteLine($"Valid payment: {amountEtb:N2} ETB");
    }
}
```

**`Program.cs`**
```csharp
using AddisEats.Catalog;

var restaurant = new Restaurant { Id = 14, Name = "Yod Abyssinia", Area = "Bole" };
Console.WriteLine(restaurant.DisplayName);

var c1 = new Customer("Almaz Bekele", "+251911223344");
var c2 = new Customer("Almaz Bekele", "+251911223344");
Console.WriteLine($"Same customer record: {c1 == c2}");

decimal discounted = PricingService.FinalTotal(400m, new TenPercentDiscount());
Console.WriteLine($"Discounted total: {discounted:N2} ETB");

try
{
    PaymentValidator.ValidateEtbAmount(discounted);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
finally
{
    Console.WriteLine("Validation complete.");
}
```

### Build & Run Verification
```bash
dotnet build
dotnet run
```
```text
Yod Abyssinia (Bole)
Same customer record: True
Discounted total: 360.00 ETB
Valid payment: 360.00 ETB
Validation complete.
```