# registry.py

# --- BINARY SEARCH HELPER (Requirement: Practice manual Binary Search) ---
def binary_search(items, target):
    """
    Standard Binary Search implementation. 
    Complexity: O(log n)
    """
    lo, hi = 0, len(items) - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        if items[mid] == target:
            return mid
        elif items[mid] < target:
            lo = mid + 1
        else:
            hi = mid - 1
    return -1


# --- RECURSIVE SUM HELPER (Requirement: Practice Recursion) ---
def recursive_sum(numbers):
    """
    Sums a list of numbers using recursion.
    """
    # 1. Base Case: The simplest input (empty list)
    if not numbers:
        return 0
    # 2. Recursive Case: Process one item and call itself on the rest
    return numbers[0] + recursive_sum(numbers[1:])


class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self.balance = balance
        # Stores history as a simple list of floats/ints for the recursive sum
        self.history = []

    def deposit(self, amount):
        self.balance += amount
        self.history.append(amount)

    def withdraw(self, amount):
        if amount <= self.balance:
            self.balance -= amount
            # Withdrawals stored as negative numbers for the sum
            self.history.append(-amount)
            return True
        return False

    def __repr__(self):
        return f"{self.owner} ({self.account_number}): {self.balance} ETB"


class AccountRegistry:
    def __init__(self):
        self.by_number = {}

    def add(self, acc):
        self.by_number[acc.account_number] = acc

    # --- STEP 2: LEADERBOARD ---
    def top_by_balance(self, n=5):
        """Ranks accounts by balance using Python's built-in Timsort."""
        accts = sorted(self.by_number.values(),
                       key=lambda a: a.balance, 
                       reverse=True)
        return accts[:n]

    # --- STEP 3: FIND BY NUMBER (O(log n)) ---
    def find_by_number(self, number):
        """Uses binary search over sorted keys to find an account."""
        # Binary search requires sorted data
        nums = sorted(self.by_number.keys()) 
        
        # We call our manual binary_search function here
        i = binary_search(nums, number)
        
        # Return the account object from the dictionary using the found key
        return self.by_number[nums[i]] if i >= 0 else None

    # --- STEP 4: RECURSIVE TOTAL ---
    def total_transactions(self, number):
        """Finds account and returns the recursive sum of its history."""
        account = self.find_by_number(number)
        if account:
            # Call the recursive helper on the account's history list
            return recursive_sum(account.history)
        return 0


# --- TEST DRIVE (The 'Check Yourself' section from Page 6) ---
if __name__ == "__main__":
    reg = AccountRegistry()

    # Create sample data
    acc1 = Account("Almaz", "CBE-1005", 5000)
    acc2 = Account("Dawit", "CBE-1001", 1200)
    acc3 = Account("Hanna", "CBE-1009", 8500)
    acc4 = Account("Samuel", "CBE-1002", 300)

    for a in [acc1, acc2, acc3, acc4]:
        reg.add(a)

    # 1. Test top_by_balance(3)
    print("--- TOP 3 LEADERBOARD ---")
    for acc in reg.top_by_balance(3):
        print(acc)

    # 2. Test Binary Search
    print("\n--- SEARCHING FOR CBE-1001 ---")
    found = reg.find_by_number("CBE-1001")
    print(f"Result: {found}")

    print("\n--- SEARCHING FOR NON-EXISTENT ---")
    missing = reg.find_by_number("CBE-9999")
    print(f"Result: {missing}")

    # 3. Test Recursive Total
    print("\n--- RECURSIVE TRANSACTION TOTAL (ALMAZ) ---")
    almaz = reg.find_by_number("CBE-1005")
    almaz.deposit(1000)
    almaz.withdraw(200)
    almaz.deposit(500)
    
    total = reg.total_transactions("CBE-1005")
    print(f"Total movement (1000 - 200 + 500): {total} ETB")