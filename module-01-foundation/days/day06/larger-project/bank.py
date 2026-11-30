
# bank.py

# --- 1. SINGLETON PATTERN: BankConfig ---
# Requirement: Define rates and limits once; share one instance bank-wide.
class BankConfig:
    _instance = None

    def __new__(cls):
        if cls._instance is None:
            cls._instance = super().__new__(cls)
            # Centralized settings
            cls._instance.interest_rate = 0.05
            cls._instance.overdraft_limit = 1000
        return cls._instance


# --- 2. OBSERVER PATTERN: Alert Services (SRP) ---
# Requirement: Move notification out of Account; observers implement update().
class SMSAlert:
    def update(self, event_message):
        print(f"[TeleBirr SMS] {event_message}")

class AuditLog:
    def update(self, event_message):
        print(f"[Audit Log] Entry: {event_message}")


# --- 3. BASE CLASS: Account (Refactored for SRP & Observer) ---
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.number = number
        self._balance = balance
        self._observers = []  # List of subscribed observers

    @property
    def balance(self):
        return self._balance

    # Requirement: Add subscribe() and _notify()
    def subscribe(self, observer):
        self._observers.append(observer)

    def _notify(self, message):
        for observer in self._observers:
            observer.update(message)

    def deposit(self, amount):
        if amount <= 0:
            raise ValueError("Amount must be positive")
        self._balance += amount
        self._notify(f"Deposited {amount} ETB. New balance: {self.balance}")

    def withdraw(self, amount):
        """Base withdrawal: No overdrafts."""
        if amount <= 0:
            raise ValueError("Amount must be positive")
        if amount > self._balance:
            print(f"Rejected: Insufficient funds for {self.owner}")
            return False
        self._balance -= amount
        self._notify(f"Withdrew {amount} ETB. New balance: {self.balance}")
        return True

    def statement(self):
        print(f"Account: {self.owner} | Balance: {self.balance} ETB")


# --- 4. SUBCLASSES (Using Singleton Config) ---

class SavingsAccount(Account):
    def add_interest(self):
        config = BankConfig()  # Access shared singleton instance
        interest = self.balance * config.interest_rate
        self.deposit(interest)

    def statement(self):
        print(f"[SAVINGS] {self.owner} | Balance: {self.balance} ETB")

class CurrentAccount(Account):
    def withdraw(self, amount):
        config = BankConfig()  # Access shared singleton instance
        if amount <= 0:
            raise ValueError("Amount must be positive")
        
        # Use singleton overdraft limit
        if amount > self.balance + config.overdraft_limit:
            print(f"Rejected: Overdraft limit exceeded for {self.owner}")
            return False
            
        self._balance -= amount
        self._notify(f"Withdrew {amount} ETB (Overdraft used). Balance: {self.balance}")
        return True

    def statement(self):
        print(f"[CURRENT] {self.owner} | Balance: {self.balance} ETB")


# --- 5. FACTORY PATTERN: AccountFactory ---
# Requirement: Create accounts by type name; clean and open to extension.
class AccountFactory:
    @staticmethod
    def create(kind, owner, number, balance=0):
        if kind == "savings":
            return SavingsAccount(owner, number, balance)
        elif kind == "current":
            return CurrentAccount(owner, number, balance)
        else:
            raise ValueError(f"Unknown account type: {kind}")


# --- 6. DRIVE THE PROJECT (Testing the Refactor) ---
if __name__ == "__main__":
    # Test Singleton
    config1 = BankConfig()
    config2 = BankConfig()
    print(f"Singleton Check: {config1 is config2}") # True

    # Test Factory
    acc1 = AccountFactory.create("savings", "Almaz", "CBE-1001", 1000)
    acc2 = AccountFactory.create("current", "Dawit", "CBE-1002", 500)

    # Test Observer
    telebirr = SMSAlert()
    logger = AuditLog()

    acc1.subscribe(telebirr)
    acc2.subscribe(telebirr)
    acc2.subscribe(logger) # acc2 has two observers

    print("\n--- Processing Almaz (Savings) ---")
    acc1.add_interest() # Should fire SMS

    print("\n--- Processing Dawit (Current) ---")
    acc2.withdraw(1200) # Should fire SMS and Log via Overdraft