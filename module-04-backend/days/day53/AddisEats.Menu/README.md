# AddisEats.Menu — Addis Eats Menu Service

A .NET 8 C# console application built for **Day 53 (Language Fundamentals II)**. It models menu items with an immutable `record`, manages them in a `MenuService` using LINQ queries and defensive validation, handles empty categories safely without throwing, and applies interchangeable discount strategies via `IDiscountPolicy`.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Setup & Running

```bash
cd AddisEats.Menu
dotnet run
```

To verify compilation only:

```bash
dotnet build
```

---

## Project Structure

```text
AddisEats.Menu/
├── AddisEats.Menu.csproj
├── .gitignore
├── Program.cs                        # Seeds 8 items and prints full menu & discount report
├── Models/
│   ├── MenuItem.cs                   # Immutable record (Id, Name, Category, PriceEtb)
│   └── CategoryTotals.cs             # Record for category TotalEtb & AverageEtb
├── Discounts/
│   ├── IDiscountPolicy.cs            # Discount contract (Apply)
│   ├── TenPercentDiscountPolicy.cs   # 10% off implementation
│   └── FlatFiftyEtbDiscountPolicy.cs # 50 ETB flat discount (floored at 0.00 ETB)
└── Services/
    └── MenuService.cs                # Private list, validation, LINQ queries, discount execution
```

---

## Key Concepts Exercised

1. **Records for Data (`MenuItem`, `CategoryTotals`)**
   - Immutable `init`-only properties, value-based equality, and concise one-line definitions.
2. **Encapsulation & Deliberate Exceptions (`MenuService.Add`)**
   - Stores items in a `private readonly List<MenuItem>`.
   - Throws `ArgumentException` if an item's `PriceEtb <= 0m`.
3. **LINQ Throughout (`Where`, `OrderBy`, `Any`, `Sum`, `Average`, `Select`)**
   - `GetByCategory` filters case-insensitively and sorts ascending by `PriceEtb` with LINQ.
   - `GetCategoryTotals` checks `matching.Any()` **before** calling `Average(...)`, returning `(0.00m, 0.00m)` for empty categories instead of throwing `InvalidOperationException`.
4. **Interfaces & Dependency Inversion (`IDiscountPolicy`)**
   - `MenuService.ApplyDiscount` depends on `IDiscountPolicy`, allowing `TenPercentDiscountPolicy` and `FlatFiftyEtbDiscountPolicy` to be swapped without changing the service.
5. **Decimal Precision**
   - All ETB prices, percentages (`0.90m`), and flat discounts (`50m`) use `decimal` with the `m` suffix.

---

## Expected Console Report

```text
================ Addis Eats Menu Report ================

--- Category: Mains ---
  #3  Shiro Tegamino              180.00 ETB
  #1  Doro Wat                    320.00 ETB
  #2  Kitfo Special               450.00 ETB
  Total:     950.00 ETB
  Average:   316.67 ETB

--- Category: Drinks ---
  #6  Spiced Tea                   35.00 ETB
  #4  Buna (Ethiopian Coffee)      45.00 ETB
  #5  Fresh Mango Juice           110.00 ETB
  Total:     190.00 ETB
  Average:    63.33 ETB

--- Category: Sides ---
  #7  Extra Injera                 30.00 ETB
  #8  Ayib (Cottage Cheese)        95.00 ETB
  Total:     125.00 ETB
  Average:    62.50 ETB

--- Category: Desserts ---
  (No items in this category)
  Total:       0.00 ETB
  Average:     0.00 ETB

--- Discount Policies ---
  Kitfo Special   Base: 450.00 ETB | 10% Off: 405.00 ETB | 50 ETB Off: 400.00 ETB
  Spiced Tea      Base:  35.00 ETB | 10% Off:  31.50 ETB | 50 ETB Off:   0.00 ETB

--- Validation Check ---
  Rejected invalid item as expected: Price must be greater than zero. (Parameter 'item')

========================================================
```