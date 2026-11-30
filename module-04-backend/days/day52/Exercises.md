# Module 4 · Day 52 — Track Setup & Language Fundamentals I (Exercises)

> **Track:** .NET (C#) · Module 4 — Backend Track  
> **Project:** `AddisEats.Exercises` (`net8.0`)  
> **Git Workflow Note:** Push each exercise to GitHub as a separate commit. Ensure `bin/` and `obj/` are listed in `.gitignore`.

---

## Table of Contents
1. [Exercise 1 — Verify .NET SDK & `environment.txt`](#exercise-1--verify-net-sdk--environmenttxt)
2. [Exercise 2 — Scaffold `AddisEats.Exercises` & Print Header](#exercise-2--scaffold-addiseatsexercises--print-header)
3. [Exercise 3 — Primitive Types with Addis Eats Values](#exercise-3--primitive-types-with-addis-eats-values)
4. [Exercise 4 — Right-Aligned Three-Line Receipt (`N2`)](#exercise-4--right-aligned-three-line-receipt-n2)
5. [Exercise 5 — Integer Division vs. Decimal Division](#exercise-5--integer-division-vs-decimal-division)
6. [Exercise 6 — Value Types (`int`) vs. Reference Types (`List<string>`)](#exercise-6--value-types-int-vs-reference-types-liststring)
7. [Exercise 7 — Three Safe Ways to Read a Nullable `string?`](#exercise-7--three-safe-ways-to-read-a-nullable-string)
8. [Exercise 8 — Safe Currency Input with `decimal.TryParse`](#exercise-8--safe-currency-input-with-decimaltryparse)

---

## Exercise 1 — Verify .NET SDK & `environment.txt`

Run the following command in your terminal inside the repository folder to save your SDK environment details to `environment.txt`:

```bash
dotnet --version
dotnet --info > environment.txt
```

### Example `environment.txt` Output
*(Your local output should show a `.NET SDK` `8.0.x` entry and your OS/RID details.)*

```text
.NET SDK:
 Version:           8.0.404
 Commit:            ...

Runtime Environment:
 OS Name:     Windows / Ubuntu / macOS
 OS Version:  ...
 RID:         win-x64 / linux-x64 / osx-arm64
```

> **Troubleshooting (if `dotnet` is not found):** Your shell likely has a stale `PATH`. Close the terminal completely and open a new one before reinstalling (on Linux, log out and back in if needed). If it still fails, record the exact commands you ran and the error output inside `environment.txt`.

---

## Exercise 2 — Scaffold `AddisEats.Exercises` & Print Header

### Terminal Commands
```bash
dotnet new console -o AddisEats.Exercises
cd AddisEats.Exercises
dotnet run
```

### `Program.cs`
```csharp
string studentName = "Abebe Kebede";
DateTime today = DateTime.Today;
string trackTitle = "CodeOps Module 4 — .NET track";

Console.WriteLine(studentName);
Console.WriteLine($"{today:dd MMM yyyy}");
Console.WriteLine(trackTitle);
```

### Sample Output
```text
Abebe Kebede
22 Nov 2026
CodeOps Module 4 — .NET track
```

---

## Exercise 3 — Primitive Types with Addis Eats Values

### `Program.cs`
```csharp
int orderId = 1042;
long unixTimestampMs = 1795382400000L;
decimal orderTotal = 480.50m;
double deliveryDistanceKm = 3.75;
bool isDelivered = false;
char kitchenTier = 'A';
string restaurantName = "Yod Abyssinia";
DateTime placedAtUtc = DateTime.UtcNow;

Console.WriteLine($"int: {orderId}");
Console.WriteLine($"long: {unixTimestampMs}");
Console.WriteLine($"decimal: {orderTotal}");
Console.WriteLine($"double: {deliveryDistanceKm}");
Console.WriteLine($"bool: {isDelivered}");
Console.WriteLine($"char: {kitchenTier}");
Console.WriteLine($"string: {restaurantName}");
Console.WriteLine($"DateTime: {placedAtUtc:O}");
```

### Sample Output
```text
int: 1042
long: 1795382400000
decimal: 480.50
double: 3.75
bool: False
char: A
string: Yod Abyssinia
DateTime: 2026-11-22T19:07:00.0000000Z
```

---

## Exercise 4 — Right-Aligned Three-Line Receipt (`N2`)

### `Program.cs`
```csharp
decimal subtotal = 1480.5m;
decimal deliveryFee = 60m;
decimal total = subtotal + deliveryFee;

Console.WriteLine($"Subtotal:     {subtotal,10:N2} ETB");
Console.WriteLine($"Delivery Fee: {deliveryFee,10:N2} ETB");
Console.WriteLine($"Total:        {total,10:N2} ETB");
```

### Sample Output
```text
Subtotal:       1,480.50 ETB
Delivery Fee:      60.00 ETB
Total:          1,540.50 ETB
```

---

## Exercise 5 — Integer Division vs. Decimal Division

### `Program.cs`
```csharp
int intDivision = 7 / 2;
decimal decimalDivision = (decimal)7 / 2;

Console.WriteLine($"int (7 / 2): {intDivision}");
Console.WriteLine($"decimal ((decimal)7 / 2): {decimalDivision}");

// Use decimal division for a delivery fee split three ways because integer division truncates and silently loses money (e.g., 100 / 3 drops 1 ETB).
```

### Sample Output
```text
int (7 / 2): 3
decimal ((decimal)7 / 2): 3.5
```

---

## Exercise 6 — Value Types (`int`) vs. Reference Types (`List<string>`)

### `Program.cs`
```csharp
// Value type: assigning copies the actual value, so changing b leaves a unchanged.
int a = 120;
int b = a;
b = 140;

Console.WriteLine($"int a: {a}");
Console.WriteLine($"int b: {b}");

// Reference type: assigning copies the memory address, so both variables point to the same List<string> and changing list2 also mutates list1.
var list1 = new List<string> { "Bole" };
var list2 = list1;
list2.Add("Piassa");

Console.WriteLine($"list1: {string.Join(", ", list1)}");
Console.WriteLine($"list2: {string.Join(", ", list2)}");
```

### Sample Output
```text
int a: 120
int b: 140
list1: Bole, Piassa
list2: Bole, Piassa
```

---

## Exercise 7 — Three Safe Ways to Read a Nullable `string?`

### `Program.cs`
```csharp
string? deliveryNote = null;

// 1. Explicit null check
if (deliveryNote != null)
{
    Console.WriteLine($"1. Explicit null check length: {deliveryNote.Length}");
}
else
{
    Console.WriteLine("1. Explicit null check length: 0 (note was null)");
}

// 2. Null-coalescing operator (??)
int lengthFromCoalescing = (deliveryNote ?? string.Empty).Length;
Console.WriteLine($"2. Null-coalescing (??) length: {lengthFromCoalescing}");

// 3. Null-conditional operator (?.)
int? lengthFromConditional = deliveryNote?.Length;
Console.WriteLine($"3. Null-conditional (?.) length: {lengthFromConditional}");
```

### Sample Output
```text
1. Explicit null check length: 0 (note was null)
2. Null-coalescing (??) length: 0
3. Null-conditional (?.) length: 
```

*(None of the three approaches throw a `NullReferenceException` when `deliveryNote` is `null`.)*

---

## Exercise 8 — Safe Currency Input with `decimal.TryParse`

### `Program.cs`
```csharp
Console.Write("Enter an ETB amount: ");
string? entry = Console.ReadLine();

if (!decimal.TryParse(entry, out decimal amount) || amount <= 0m)
{
    Console.WriteLine("Rejected: please enter a valid numeric ETB amount greater than 0.");
}
else
{
    Console.WriteLine($"Accepted amount: {amount:N2} ETB");
}
```

### Test Run (`"four hundred"`)
```text
Enter an ETB amount: four hundred
Rejected: please enter a valid numeric ETB amount greater than 0.
```

### Test Run (`"1250.5"`)
```text
Enter an ETB amount: 1250.5
Accepted amount: 1,250.50 ETB
```