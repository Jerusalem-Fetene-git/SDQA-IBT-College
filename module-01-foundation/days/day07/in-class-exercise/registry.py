# registry.py

# --- FROM DAY 6 (Base Account Classes) ---
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self._balance = balance
        # STEP 4: Transaction history stack (LIFO)
        self._history = [] 

    @property
    def balance(self):
        return self._balance

    def deposit(self, amount):
        if amount <= 0: return
        self._balance += amount
        # Push to stack: (type, amount)
        self._history.append(('deposit', amount))
        print(f"Deposited {amount} ETB to {self.account_number}")

    def withdraw(self, amount):
        if amount <= 0 or amount > self._balance: return False
        self._balance -= amount
        # Push to stack
        self._history.append(('withdraw', amount))
        print(f"Withdrew {amount} ETB from {self.account_number}")
        return True

    # STEP 5: Undo functionality using the Stack
    def undo_last(self):
        if not self._history:
            print("No transactions to undo.")
            return

        # Pop the most recent transaction (LIFO)
        last_action, amount = self._history.pop()
        
        if last_action == 'deposit':
            self._balance -= amount
        elif last_action == 'withdraw':
            self._balance += amount
            
        print(f"UNDO: Reversed {last_action} of {amount} ETB. New Balance: {self.balance} ETB")

    def __repr__(self):
        return f"Account({self.account_number}, {self.owner}, {self.balance} ETB)"


# --- STEP 2 & 3: THE ACCOUNT REGISTRY ---
class AccountRegistry:
    def __init__(self):
        # Stores accounts in a dict for O(1) lookup by account number
        self._accounts = {}

    def add(self, acc):
        """Adds an account to the registry."""
        self._accounts[acc.account_number] = acc

    def find(self, number):
        """O(1) lookup by account number."""
        return self._accounts.get(number)

    def list_all(self):
        """Returns an ordered list of all accounts."""
        # Note: In Python 3.7+, dicts maintain insertion order
        return list(self._accounts.values())


# --- TESTING THE REGISTRY (Step 5) ---
if __name__ == "__main__":
    registry = AccountRegistry()

    # Create and add accounts
    acc1 = Account("Almaz", "CBE-101", 1000)
    acc2 = Account("Dawit", "CBE-102", 500)
    
    registry.add(acc1)
    registry.add(acc2)

    # Demonstrate O(1) lookup
    print("--- Registry Search ---")
    target = registry.find("CBE-101")
    print(f"Found: {target}")

    # Demonstrate History Stack & Undo
    print("\n--- Transaction & Undo Testing ---")
    target.deposit(500)   # Balance 1500
    target.withdraw(200)  # Balance 1300
    target.statement_brief() if hasattr(target, 'statement_brief') else print(target)

    target.undo_last()    # Should reverse the 200 withdrawal (Balance 1500)
    target.undo_last()    # Should reverse the 500 deposit (Balance 1000)

    # Demonstrate List All
    print("\n--- All Accounts in Registry ---")
    for acc in registry.list_all():
        print(acc)