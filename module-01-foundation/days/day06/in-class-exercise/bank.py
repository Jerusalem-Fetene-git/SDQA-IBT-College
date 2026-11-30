
# bank.py

# --- STEP 2 & 4: OBSERVER PATTERN (SRP) ---
# We split alerts into their own classes so Account doesn't need 
# to know HOW to send an SMS or Log.
class SMSAlert:
    def update(self, event):
        """Reacts to a transaction event."""
        print(f"[TeleBirr SMS] Notification: {event}")

class AuditLog:
    def update(self, event):
        """Records the transaction to a 'log'."""
        print(f"[LOG] File entry: {event}")


# --- DAY 5 BASE CLASSES REFACTORED ---
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self._balance = balance  # Protected for child access
        self._observers = []     # List of subscribers

    @property
    def balance(self):
        return self._balance

    # STEP 4: Observer logic
    def subscribe(self, observer):
        """Attach an alert service."""
        self._observers.append(observer)

    def _notify(self, event):
        """Tell all subscribers that something happened."""
        for obs in self._observers:
            obs.update(event)

    def deposit(self, amount):
        if amount <= 0:
            raise ValueError("Deposit must be positive")
        self._balance += amount
        self._notify(f"Deposit of {amount} ETB")

    def withdraw(self, amount):
        if amount <= 0:
            raise ValueError("Withdrawal must be positive")
        if amount > self._balance:
            return False
        self._balance -= amount
        self._notify(f"Withdrawal of {amount} ETB")
        return True

    def statement(self):
        print(f"Account: {self.owner} | Balance: {self.balance} ETB")


class SavingsAccount(Account):
    def __init__(self, owner, number, balance=0, rate=0.05):
        super().__init__(owner, number, balance)
        self.rate = rate

    def add_interest(self):
        interest = self.balance * self.rate
        self.deposit(interest) # Reuses notify logic

    def statement(self):
        print(f"[SAVINGS] {self.owner} | Balance: {self.balance} ETB")


class CurrentAccount(Account):
    def __init__(self, owner, number, balance=0, overdraft=1000):
        super().__init__(owner, number, balance)
        self.overdraft = overdraft

    def withdraw(self, amount):
        if amount <= 0:
            raise ValueError("Withdrawal must be positive")
        if amount > self.balance + self.overdraft:
            print(f"Transaction Rejected: Over limit for {self.owner}")
            return False
        
        self._balance -= amount
        self._notify(f"Withdrawal of {amount} ETB (Overdraft allowed)")
        return True

    def statement(self):
        print(f"[CURRENT] {self.owner} | Balance: {self.balance} ETB")


# --- STEP 3: ACCOUNT FACTORY (Creational Pattern) ---
class AccountFactory:
    @staticmethod
    def create(kind, owner, number, balance=0):
        """Centralized creation logic."""
        if kind == "savings":
            return SavingsAccount(owner, number, balance)
        elif kind == "current":
            return CurrentAccount(owner, number, balance)
        else:
            raise ValueError(f"Unknown account type: {kind}")


# --- STEP 5: DRIVE THE PROJECT ---
if __name__ == "__main__":
    # Create an alert observer
    telebirr = SMSAlert()
    logger = AuditLog()

    # 1. Create accounts via the Factory
    acc1 = AccountFactory.create("savings", "Almaz", "CBE-001", 1500)
    acc2 = AccountFactory.create("current", "Dawit", "CBE-002", 500)

    # 2. Attach the alerts (Observer Pattern)
    # Notice the Account class doesn't care WHAT these are, just that they have .update()
    acc1.subscribe(telebirr)
    acc2.subscribe(telebirr)
    acc2.subscribe(logger) # acc2 has two observers!

    print("--- Running Transactions ---")
    
    # 3. Perform actions and see the observers fire
    acc1.withdraw(200) # Triggers one SMS
    print("-" * 20)
    acc2.withdraw(800) # Triggers SMS AND Audit Log (overdraft)

    print("\n--- Final Statements ---")
    acc1.statement()
    acc2.statement()