# registry.py

# --- UPDATED ACCOUNT CLASS ---
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self._balance = balance
        # Requirement: Give each account a history stack (LIFO)
        self._history = [] 

    @property
    def balance(self):
        return self._balance

    def deposit(self, amount):
        if amount <= 0:
            raise ValueError("Amount must be positive")
        self._balance += amount
        # Requirement: Push a record on every deposit
        self._history.append(('deposit', amount))
        print(f"Deposited {amount} ETB to {self.account_number}")

    def withdraw(self, amount):
        if amount <= 0:
            raise ValueError("Amount must be positive")
        if amount > self._balance:
            print(f"Rejected: Insufficient funds for {self.owner}")
            return False
            
        self._balance -= amount
        # Requirement: Push a record on every withdrawal
        self._history.append(('withdraw', amount))
        print(f"Withdrew {amount} ETB from {self.account_number}")
        return True

    # Requirement: Add undo_last() using the LIFO stack
    def undo_last(self):
        """Pops the most recent transaction and reverses its effect."""
        if not self._history:
            print("No transactions to undo.")
            return

        # LIFO: pop the most recent item
        action, amount = self._history.pop()
        
        if action == 'deposit':
            self._balance -= amount
        elif action == 'withdraw':
            self._balance += amount
            
        print(f"UNDO SUCCESS: Reversed {action} of {amount} ETB. New Balance: {self._balance} ETB")

    def __repr__(self):
        return f"Account({self.account_number}, {self.owner}, {self.balance} ETB)"


# --- ACCOUNT REGISTRY ---
class AccountRegistry:
    def __init__(self):
        # Requirement: dict keyed by account number for O(1) find
        self.by_number = {} 
        # Requirement: list alongside for insertion order
        self.order = [] 

    def add(self, acc):
        """Adds account to registry. Big-O: O(1)"""
        self.by_number[acc.account_number] = acc
        self.order.append(acc.account_number)

    def find(self, number):
        """Finds account by number. Big-O: O(1)"""
        return self.by_number.get(number)

    def list_all(self):
        """Returns all accounts in insertion order. Big-O: O(n)"""
        return [self.by_number[num] for num in self.order]


# --- TEST DRIVE ---
if __name__ == "__main__":
    registry = AccountRegistry()

    # 1. Add accounts
    acc1 = Account("Almaz", "CBE-101", 1000)
    acc2 = Account("Dawit", "CBE-102", 500)
    registry.add(acc1)
    registry.add(acc2)

    # 2. Test O(1) Lookup
    print(f"Finding CBE-101: {registry.find('CBE-101')}")

    # 3. Test History Stack & Undo
    print("\n--- Testing Transactions and Undo ---")
    almaz = registry.find('CBE-101')
    almaz.deposit(500)  # History: [('deposit', 500)]
    almaz.withdraw(200) # History: [('deposit', 500), ('withdraw', 200)]
    
    print(f"Current Balance: {almaz.balance} ETB") # 1300
    almaz.undo_last()   # Reverses the 200 withdrawal
    print(f"Balance after Undo: {almaz.balance} ETB") # 1500

    # 4. Test ordered listing
    print("\n--- All Registered Accounts ---")
    for a in registry.list_all():
        print(a)