# implementation for the Addis Bank — Account Management System (V1) 
class Account:
    def __init__(self, owner, number, balance=0):
        # Public attributes
        self.owner = owner
        self.account_number = number
        # Private attribute (internal state)
        self.__balance = balance

    @property
    def balance(self):
        """Expose the balance through a read-only property."""
        return self.__balance

    def deposit(self, amount):
        """Add money to balance, rejecting non-positive amounts."""
        if amount <= 0:
            raise ValueError("Amount must be positive")
        self.__balance += amount
        print(f"Success: Deposited {amount} ETB into account {self.account_number}.")

    def withdraw(self, amount):
        """
        Subtract money from balance. 
        Rejects non-positive amounts and prevents overdrafts.
        """
        if amount <= 0:
            raise ValueError("Withdrawal amount must be positive")
        
        if amount > self.__balance:
            print(f"Transaction Rejected: Insufficient funds for {self.owner}.")
            return # Exit the method without changing the balance
            
        self.__balance -= amount
        print(f"Success: Withdrew {amount} ETB from account {self.account_number}.")

    def statement(self):
        """Print the current account status in a clean format."""
        print("\n" + "="*30)
        print("      ADDIS BANK STATEMENT")
        print("="*30)
        print(f"Account Holder: {self.owner}")
        print(f"Account No:     {self.account_number}")
        print(f"Current Balance: {self.balance} ETB")
        print("="*30 + "\n")


# --- Testing the implementation (The 'Check yourself' section on Page 7) ---
if __name__ == "__main__":
    # 1. Create two different accounts to prove independence
    acc1 = Account("Almaz Bekele", "CBE-1001", 1500)
    acc2 = Account("Dawit Tesfaye", "CBE-1002", 500)

    # 2. Test valid transactions
    acc1.deposit(500)
    acc1.withdraw(200)

    # 3. Test overdraft rejection
    acc2.withdraw(1000) 

    # 4. Test read-only property (This should raise an AttributeError if uncommented)
    # acc1.balance = 99999 

    # 5. Display statements
    acc1.statement()
    acc2.statement()