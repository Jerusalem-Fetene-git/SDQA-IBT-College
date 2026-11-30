# Day 5 in-class exercise, here is the updated implementation. This code expands on the work 
# from Day 4 by adding inheritance, method overriding, and demonstrating polymorphism.
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self.__balance = balance  # Private attribute

    @property
    def balance(self):
        return self.__balance

    def deposit(self, amount):
        if amount <= 0:
            raise ValueError("Deposit must be positive.")
        self.__balance += amount

    def withdraw(self, amount):
        if amount <= 0:
            raise ValueError("Withdrawal must be positive.")
        if amount > self.__balance:
            print(f"Insufficient funds for {self.owner}")
            return
        self.__balance -= amount

    def statement(self):
        # Base version of the statement
        print(f"Account: {self.owner} | Balance: {self.balance} ETB")


# STEP 2: Add SavingsAccount with a rate and add_interest()
class SavingsAccount(Account):
    def __init__(self, owner, number, balance=0, rate=0.05):
        # Use super() to run the parent's setup first
        super().__init__(owner, number, balance)
        self.rate = rate

    def add_interest(self):
        interest = self.balance * self.rate
        self.deposit(interest)  # Reuse parent's deposit method
        print(f"Interest of {interest} ETB added to {self.owner}'s account.")

    # STEP 4: Override statement() to label the account type
    def statement(self):
        print(f"[SAVINGS] {self.owner} | Balance: {self.balance} ETB (Rate: {self.rate*100}%)")


# STEP 3: Add CurrentAccount with an overdraft and an overridden withdraw()
class CurrentAccount(Account):
    def __init__(self, owner, number, balance=0, overdraft=1000):
        super().__init__(owner, number, balance)
        self.overdraft = overdraft

    # Override withdraw to allow for overdraft logic
    def withdraw(self, amount):
        if amount <= 0:
            raise ValueError("Withdrawal must be positive.")
        
        # Check if withdrawal exceeds balance + overdraft limit
        if amount > self.balance + self.overdraft:
            print(f"Over limit! {self.owner} cannot withdraw {amount} ETB")
        else:
            # Note: Accessing __balance from parent requires name mangling
            # or a protected attribute. Following slide 24 logic:
            self._Account__balance -= amount
            print(f"Withdrew {amount} ETB. New balance: {self.balance} ETB")

    # STEP 4: Override statement() to label the account type
    def statement(self):
        print(f"[CURRENT] {self.owner} | Balance: {self.balance} ETB (OD Limit: {self.overdraft} ETB)")


# STEP 5: Loop over a mixed list and call statement() (Polymorphism)
if __name__ == "__main__":
    # Create a family of accounts
    bank_accounts = [
        Account("Hanna", "CBE-001", 1500),
        SavingsAccount("Almaz", "CBE-002", 1500, rate=0.07),
        CurrentAccount("Dawit", "CBE-003", 800, overdraft=500)
    ]

    print("--- ADDIS BANK DAILY STATEMENTS ---")
    
    # Polymorphism in action: 
    # The loop doesn't care which type of account it is; 
    # it calls .statement() and the object provides the right version.
    for acc in bank_accounts:
        acc.statement()

    print("\n--- PROCESSING TRANSACTIONS ---")
    # Demonstrate specific child behaviors
    bank_accounts[1].add_interest()  # Savings specific
    bank_accounts[2].withdraw(1200)   # Current specific (uses overdraft)