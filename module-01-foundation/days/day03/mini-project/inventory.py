# inventory.py - Pharmacy Inventory Tracker

def load_stock():
    stock = {}
    try:
        with open("stock.txt", "r") as f:
            for line in f:
                if line.strip(): # skip empty lines
                    item, qty = line.strip().split(",")
                    stock[item] = int(qty)
        print("--- Stock loaded successfully ---")
    except FileNotFoundError:
        print("--- No stock file yet — starting with an empty inventory ---")
    return stock

def adjust(stock, item, amount):
    """
    Increases or decreases an item's quantity.
    Uses .get() to prevent KeyError if the item is new.
    """
    stock[item] = stock.get(item, 0) + amount
    print(f"Updated {item}. New quantity: {stock[item]}")

def save_stock(stock):
    """Writes the updated dictionary back to stock.txt"""
    try:
        with open("stock.txt", "w") as f:
            for item, qty in stock.items():
                f.write(f"{item},{qty}\n")
        print("--- Changes saved to stock.txt ---")
    except Exception as e:
        print(f"An error occurred while saving: {e}")

def main():
    # 1. Load the data
    my_stock = load_stock()

    # 2. Show current low stock items (Requirement: quantity < 10)
    # Using a list comprehension as suggested on page 9
    low = [item for item, qty in my_stock.items() if qty < 10]
    print(f"Low stock alert (< 10 units): {low}")

    # 3. Interactive loop for the user
    print("\n--- Pharmacy Management System ---")
    print("Commands: 'add' to update stock, 'save' to exit and save.")
    
    while True:
        action = input("\nWhat would you like to do? (add/save): ").lower()
        
        if action == "add":
            item_name = input("Enter item name: ")
            try:
                change = int(input("Enter amount to add (use negative for sales): "))
                adjust(my_stock, item_name, change)
            except ValueError:
                print("Error: Please enter a whole number for the quantity.")
        
        elif action == "save":
            save_stock(my_stock)
            print("Goodbye!")
            break
        else:
            print("Unknown command. Type 'add' or 'save'.")

if __name__ == "__main__":
    main()