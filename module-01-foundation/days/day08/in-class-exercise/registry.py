# enhanced Account Registry. This version incorporates a balance leaderboard 
#(sorting), an O(logn) search (binary search), and a recursive transaction summation.

# # registry.py

# --- BINARY SEARCH HELPER (Step 3) ---
def binary_search(items, target):
    """Standard Binary Search implementation. Complexity: O(log n)"""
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


class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self._balance = balance
        self._history = []  # List of tuples: (type, amount)

    @property
    def balance(self):
        return self._balance

    def deposit(self, amount):
        self._balance += amount
        self._history.append(('deposit', amount))

    def withdraw(self, amount):
        if amount <= self._balance:
            self._balance -= amount
            self._history.append(('withdraw', amount))
            return True
        return False

    # --- STEP 4: RECURSIVE TOTAL ---
    def total_transactions(self, data=None):
        """Recursively sums all transaction amounts. Complexity: O(n)"""
        # Initialize data on first call
        if data is None:
            data = [h[1] for h in self._history]
            
        # Base Case: Empty list
        if not data:
            return 0
        
        # Recursive Case: first item + total of the rest
        return data[0] + self.total_transactions(data[1:])

    def __repr__(self):
        return f"{self.owner} ({self.account_number}): {self.balance} ETB"


class AccountRegistry:
    def __init__(self):
        self.by_number = {} # Dictionary for O(1) primary lookup

    def add(self, acc):
        self.by_number[acc.account_number] = acc

    # --- STEP 2: LEADERBOARD ---
    def top_by_balance(self, n=5):
        """Returns top n accounts by balance. Complexity: O(n log n)"""
        return sorted(
            self.by_number.values(), 
            key=lambda a: a.balance, 
            reverse=True
        )[:n]

    # --- STEP 3: BINARY SEARCH FIND ---
    def find_by_number(self, number):
        """Finds an account using binary search on sorted keys. Complexity: O(log n)"""
        # Note: Binary search requires sorted data. 
        # In a real app, we would keep this list sorted as we add items.
        sorted_keys = sorted(self.by_number.keys())
        
        index = binary_search(sorted_keys, number)
        
        if index != -1:
            key = sorted_keys[index]
            return self.by_number[key]
        return None


# --- STEP 5: TEST ON SAMPLE DATA ---
if __name__ == "__main__":
    reg = AccountRegistry()

    # Create Sample Data
    data = [
        Account("Almaz", "CBE-1005", 5000),
        Account("Dawit", "CBE-1001", 1200),
        Account("Hanna", "CBE-1009", 8500),
        Account("Samuel", "CBE-1002", 300)
    ]
    for acc in data:
        reg.add(acc)

    # 1. Test Leaderboard (Sorting)
    print("--- TOP 2 ACCOUNTS BY BALANCE ---")
    for acc in reg.top_by_balance(2):
        print(acc)

    # 2. Test Binary Search (Searching)
    print("\n--- BINARY SEARCH FOR CBE-1001 ---")
    result = reg.find_by_number("CBE-1001")
    print(f"Found: {result}" if result else "Not found")

    # 3. Test Recursive Total (Recursion)
    print("\n--- RECURSIVE TRANSACTION TOTAL (ALMAZ) ---")
    almaz = reg.find_by_number("CBE-1005")
    almaz.deposit(500)
    almaz.withdraw(200)
    # Total of 500 and 200 = 700
    print(f"Total volume of movement: {almaz.total_transactions()} ETB")