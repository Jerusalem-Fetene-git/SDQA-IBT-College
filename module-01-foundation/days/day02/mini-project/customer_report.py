# Day02 Mini-Project: TeleBirr Customer Report.
# customer_report.py

# Requirement 1: Store at least five customers as a list of (name, balance) pairs.
customers = [
    ("Almaz", 1500),
    ("Dawit", 700),
    ("Tigist", 200),
    ("Hanna", 1200),
    ("Samuel", 450),
]

# Requirement 2: Write a function tier(balance) that returns the tier name.
# Using 'return' allows the value to be used for both printing and counting.
def tier(balance):
    if balance >= 1000:
        return "Premium"
    elif balance >= 500:
        return "Standard"
    else:
        return "Basic"

# Initialize counters to track the summary totals
premium_total = 0
standard_total = 0
basic_total = 0

print("--- TeleBirr Customer Report ---")

# Requirement 3: Loop over the customers and print one line each.
for name, balance in customers:
    # Get the tier for the current customer
    current_tier = tier(balance)
    
    # Print the formatted line
    print(f"{name}: {current_tier} ({balance} ETB)")
    
    # Logic to update summary counts based on the returned tier
    if current_tier == "Premium":
        premium_total += 1
    elif current_tier == "Standard":
        standard_total += 1
    else:
        basic_total += 1

# Requirement 4: After the loop, print the summary count.
print("\n--- Summary Count ---")
print(f"Premium customers: {premium_total}")
print(f"Standard customers: {standard_total}")
print(f"Basic customers: {basic_total}")