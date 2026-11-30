# This code builds upon the Day 4 Account class, adding inheritance, 
# specialized behavior for savings and current accounts, and demonstrating polymorphism.
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self.__balance = balance  # Private attribute

    @property
    def balance(self):
        """Read-only property for the balance."""
        return self.__balance

    def deposit(self, amount):
        if amount <= 0:
            raise ValueError("Amount must be positive")
        self.__balance += amount

    def withdraw(self, amount):
        """Base withdrawal logic: no overdrafts allowed."""
        if amount <= 0:
            raise ValueError("Withdrawal amount must be positive")
        if amount > self.__balance:
            print(f"Transaction Rejected: Insufficient funds for {self.owner}.")
            return
        self.__balance -= amount

    def statement(self):
        print(f"Account Holder: {self.owner} | Balance: {self.balance} ETB")


# --- NEW INHERITED CLASSES FOR DAY 5 ---

class SavingsAccount(Account):
    def __init__(self, owner, number, balance=0, rate=0.05):
        # Requirement: Use super().__init__() to run parent setup
        super().__init__(owner, number, balance)
        self.rate = rate

    def add_interest(self):
        """Requirement: Reuses the parent's deposit() method."""
        interest = self.balance * self.rate
        self.deposit(interest)
        print(f"Interest of {interest} ETB added to {self.owner}'s account.")

    def statement(self):
        """Requirement: Override to label account type."""
        print(f"[SAVINGS] Holder: {self.owner} | Balance: {self.balance} ETB")


class CurrentAccount(Account):
    def __init__(self, owner, number, balance=0, overdraft=1000):
        super().__init__(owner, number, balance)
        self.overdraft = overdraft

    def withdraw(self, amount):
        """
        Requirement: Override withdraw() to allow balance 
        down to the overdraft limit.
        """
        if amount <= 0:
            raise ValueError("Withdrawal amount must be positive")
        
        # Check if amount is within balance + overdraft limit
        if amount > self.balance + self.overdraft:
            print(f"Transaction Rejected: Overdraft limit exceeded for {self.owner}.")
            return
        
        # Accessing private attribute from parent using name mangling
        self._Account__balance -= amount
        print(f"Withdrew {amount} ETB (Current balance: {self.balance} ETB)")

    def statement(self):
        """Requirement: Override to label account type."""
        print(f"[CURRENT] Holder: {self.owner} | Balance: {self.balance} ETB")


# --- POLYMORPHIC TEST LOOP (Requirement on Page 7) ---

if __name__ == "__main__":
    # Create a mixed list of different account objects
    bank_accounts = [
        Account("Hanna", "CBE-100", 1000),
        SavingsAccount("Almaz", "CBE-200", 1500, rate=0.07),
        CurrentAccount("Dawit", "CBE-300", 500, overdraft=200)
    ]

    print("--- ADDIS BANK DAILY PROCESSING ---")
    
    # Polymorphism in action: one loop, different behaviors
    for acc in bank_accounts:
        # Every account behaves differently depending on its class type
        acc.deposit(100)
        acc.statement()

    # Demonstrating specific behaviors
    print("\n--- SPECIFIC ACCOUNT ACTIONS ---")
    bank_accounts[1].add_interest()  # Almaz earns interest
    bank_accounts[2].withdraw(600)   # Dawit uses overdraft (500 balance + 200 OD)
    bank_accounts[2].statement()     # Should show negative balance