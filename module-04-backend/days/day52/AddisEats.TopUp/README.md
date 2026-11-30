# AddisEats.TopUp — TeleBirr Top-Up Calculator

A .NET 8 C# console application built for **Day 52 (Track Setup & Language Fundamentals I)**. It accepts a customer's name, mobile network, and top-up amount in ETB, validates the input safely, calculates network and threshold bonuses using `decimal` arithmetic, and prints an aligned receipt.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

Verify your installation:

```bash
dotnet --version
```

---

## Setup & Running

1. Create and enter the project directory (if starting from scratch):

   ```bash
   dotnet new console -o AddisEats.TopUp
   cd AddisEats.TopUp
   ```

2. Run the application:

   ```bash
   dotnet run
   ```

3. *(Optional)* Run with automatic rebuild on save:

   ```bash
   dotnet watch run
   ```

---

## Business Rules & Validation

1. **Input Parsing & Validation**
   - Uses `decimal.TryParse` so invalid strings never crash the program with a `FormatException`.
   - Rejects any input that is:
     - Not a valid number
     - Less than or equal to `0` ETB
     - Greater than `5,000` ETB

2. **Bonus Calculation** (all values kept as `decimal`)
   - **Ethio Telecom**: `5%` (`0.05m`)
   - **Safaricom**: `3%` (`0.03m`)
   - **Any other network**: `0%` (`0m`)
   - **High-value top-up**: Amounts of `1,000.00 ETB` or more receive an extra `20.00 ETB` on top of the percentage bonus.

3. **Receipt Formatting**
   - Displays `Customer`, `Network`, `Amount`, `Bonus`, and `Final Credit`.
   - Monetary values are formatted with `N2` (thousands separator and 2 decimal places) and right-aligned in a 10-character column.

---

## Sample Test Cases (6 Inputs)

### 1. Ethio Telecom — Below 1,000 ETB
- **Input:** Name = `Almaz Bekele`, Network = `Ethio Telecom`, Amount = `500`
- **Expected Output:**
  ```text
  =========== TeleBirr Top-Up Receipt ===========
  Customer     : Almaz Bekele
  Network      : Ethio Telecom
  Amount       :     500.00 ETB
  Bonus        :      25.00 ETB
  Final Credit :     525.00 ETB
  ===============================================
  ```

### 2. Ethio Telecom — 1,000 ETB or More (5% + 20 ETB)
- **Input:** Name = `Dawit Tesfaye`, Network = `Ethio Telecom`, Amount = `1500`
- **Expected Output:**
  ```text
  =========== TeleBirr Top-Up Receipt ===========
  Customer     : Dawit Tesfaye
  Network      : Ethio Telecom
  Amount       :   1,500.00 ETB
  Bonus        :      95.00 ETB
  Final Credit :   1,595.00 ETB
  ===============================================
  ```

### 3. Safaricom — Exact 1,000 ETB Boundary (3% + 20 ETB)
- **Input:** Name = `Hanna Girma`, Network = `Safaricom`, Amount = `1000`
- **Expected Output:**
  ```text
  =========== TeleBirr Top-Up Receipt ===========
  Customer     : Hanna Girma
  Network      : Safaricom
  Amount       :   1,000.00 ETB
  Bonus        :      50.00 ETB
  Final Credit :   1,050.00 ETB
  ===============================================
  ```

### 4. Other Network — Maximum Allowed Amount (0% + 20 ETB)
- **Input:** Name = `Yonas Alemu`, Network = `TeleComX`, Amount = `5000`
- **Expected Output:**
  ```text
  =========== TeleBirr Top-Up Receipt ===========
  Customer     : Yonas Alemu
  Network      : TeleComX
  Amount       :   5,000.00 ETB
  Bonus        :      20.00 ETB
  Final Credit :   5,020.00 ETB
  ===============================================
  ```

### 5. Invalid Input — Non-Numeric Amount (Rejected)
- **Input:** Name = `Sara Tadesse`, Network = `Ethio Telecom`, Amount = `five hundred`
- **Expected Output:**
  ```text
  Error: Enter a valid numeric amount greater than 0 and up to 5,000 ETB.
  ```

### 6. Invalid Input — Out-of-Range Amount (Rejected)
- **Input:** Name = `Abebe Kebede`, Network = `Safaricom`, Amount = `5500` *(or `0` / `-50`)*
- **Expected Output:**
  ```text
  Error: Enter a valid numeric amount greater than 0 and up to 5,000 ETB.
  ```

---

## Project Notes

- `bin/` and `obj/` are excluded via `.gitignore` and must never be committed.
- `<Nullable>enable</Nullable>` is active in `AddisEats.TopUp.csproj`; `Console.ReadLine()` results are handled safely as `string?`.