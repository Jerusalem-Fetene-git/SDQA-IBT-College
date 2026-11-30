# tip_calculator.py

# Step 1: Store a bill total (ETB) and a list of friends.
# We derive the number of people from the length of the list.
bill_total = 1200.00 
friends = ["Almaz", "Dawit", "Tigist", "Samuel"]
num_people = len(friends)

# Step 2: Write a function split_bill(total, people, tip_rate=0.10)
def split_bill(total, people, tip_rate=0.10):
    """
    Calculates the share per person including a tip.
    Default tip rate is 10% (0.10).
    """
    total_with_tip = total + (total * tip_rate)
    share = total_with_tip / people
    return share

# Step 3: Use the function to compute the per-person amount.
# We are using the default tip rate of 10% here.
individual_share = split_bill(bill_total, num_people)

print(f"Total Bill: {bill_total} ETB")
print(f"Number of people: {num_people}")
print("-" * 30)

# Step 4: Loop over the list of names and print each person's share.
for name in friends:
    print(f"{name}'s share: {individual_share:.2f} ETB")

print("-" * 30)
print("Payment can be sent via TeleBirr.")