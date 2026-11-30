# transaction_report.py

# Dictionary to map customer names to their total spend
customer_totals = {}

# Step 4: Wrap the file read in try / except for a missing file
try:
    # Step 1: Read transactions.txt line by line
    with open("transactions.txt", "r") as f:
        for line in f:
            # Clean the line and split by comma (assuming format: name,amount)
            # e.g., "Almaz,150.00" -> ["Almaz", "150.00"]
            parts = line.strip().split(",")
            
            if len(parts) == 2:
                name = parts[0]
                amount = float(parts[1])
                
                # Step 2: Build a dict mapping each customer to their total spend
                if name in customer_totals:
                    customer_totals[name] += amount
                else:
                    customer_totals[name] = amount

    # Step 3: Sort highest spenders first
    # sorted() converts the dict to a list of tuples and sorts by the value (index 1)
    sorted_customers = sorted(customer_totals.items(), key=lambda x: x[1], reverse=True)

    # Step 5: Write the summary to report.txt and print results
    with open("report.txt", "w") as report:
        report.write("--- TeleBirr Customer Spend Report ---\n")
        print("--- Summary of Totals ---")
        
        for name, total in sorted_customers:
            output_line = f"{name}: {total:.2f} ETB"
            print(output_line)
            report.write(output_line + "\n")

    print("\nSummary successfully written to report.txt")

except FileNotFoundError:
    print("Error: The file 'transactions.txt' was not found. Please ensure it exists.")
except ValueError:
    print("Error: Could not process transaction amounts. Check file formatting.")