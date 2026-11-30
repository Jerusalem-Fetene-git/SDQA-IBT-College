# Addis Bank Account class implementation with encapsulation and validation
class Account:
    # STEP 1: Define Account with owner, account_number, and a private __balance
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self.__balance = balance  # Private attribute (double underscore)

    # STEP 2: Add a @property to read the balance (read-only)
    @property
    def balance(self):
        """Allows reading the balance but prevents direct assignment."""
        return self.__balance

    # STEP 3 & 4: Write deposit() that validates the amount
    def deposit(self, amount):
        if amount <= 0:
            # Reject negative deposits with a clear message
            raise ValueError("Deposit amount must be positive.")
        
        self.__balance += amount
        print(f"Deposited {amount} ETB. New balance: {self.__balance} ETB")

    # STEP 3 & 4: Write withdraw() that validates amount and prevents overdrafts
    def withdraw(self, amount):
        if amount <= 0:
            raise ValueError("Withdrawal amount must be positive.")
        
        if amount > self.__balance:
            # Reject overdrafts with a clear message
            print(f"Transaction Rejected: Insufficient funds for {self.owner}.")
            return
            
        self.__balance -= amount
        print(f"Withdrew {amount} ETB. Remaining balance: {self.__balance} ETB")

    def statement(self):
        """Displays current account status."""
        print("-" * 30)
        print(f"Account Holder: {self.owner}")
        print(f"Account Number: {self.account_number}")
        print(f"Current Balance: {self.balance} ETB")
        print("-" * 30)


# STEP 5: Create two accounts and run some transactions
if __name__ == "__main__":
    # Create two account objects
    almaz = Account("Almaz Bekele", "CBE-1001", 1500)
    dawit = Account("Dawit Tesfaye", "CBE-1002", 500)

    # Transactions for Almaz
    print("--- Almaz's Transactions ---")
    almaz.deposit(500)      # Valid deposit
    almaz.withdraw(200)     # Valid withdrawal
    almaz.statement()

    # Transactions for Dawit
    print("\n--- Dawit's Transactions ---")
    dawit.withdraw(1000)    # Should trigger "Insufficient funds"
    try:
        dawit.deposit(-50)  # Should trigger ValueError
    except ValueError as e:
        print(f"Error: {e}")
    
    dawit.statement()

    # Demonstrating Encapsulation (Step 2)
    print("\n--- Encapsulation Check ---")
    # This will fail because there is no setter for balance
    try:
        almaz.balance = 999999 
    except AttributeError:
        print("Success: Cannot manually overwrite balance due to @property protection.")