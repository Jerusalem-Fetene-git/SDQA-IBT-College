# here is the implementation for bank_model.py.
# This script models the bank's organizational structure using a 
 # Tree (with recursion) and models money movements using a Graph (with Breadth-First Search).

from collections import deque

# --- PREVIOUS WORK: ACCOUNT CLASS ---
class Account:
    def __init__(self, owner, number, balance=0):
        self.owner = owner
        self.account_number = number
        self.balance = balance

# --- STEP 2 & 3: BRANCH TREE HIERARCHY ---
class Branch:
    def __init__(self, name):
        self.name = name
        self.children = []  # List of sub-branches (children)
        self.accounts = []  # List of Account objects

    def add_child(self, branch):
        self.children.append(branch)

    def add_account(self, account):
        self.accounts.append(account)

    # Requirement: Recursive total_balance()
    def total_balance(self):
        """
        Calculates the total balance of this branch and all its 
        sub-branches using recursion.
        """
        # Sum balances of accounts directly in this branch
        total = sum(a.balance for a in self.accounts)
        
        # Recursively add totals from all children (sub-branches)
        for child in self.children:
            total += child.total_balance()
            
        return total

# --- STEP 4: TRANSFERS GRAPH & BFS ---
def bfs(graph, start):
    """
    Standard Breadth-First Search to find all reachable nodes.
    Used here to see which accounts can receive funds from a start account.
    """
    seen = {start}
    queue = deque([start])
    
    while queue:
        node = queue.popleft()
        # Look up neighbours in the adjacency list
        for neighbour in graph.get(node, []):
            if neighbour not in seen:
                seen.add(neighbour)
                queue.append(neighbour)
    return seen

# --- STEP 5: RUN THE MODEL ---
if __name__ == "__main__":
    # 1. Setup Tree (Hierarchy)
    head_office = Branch("Head Office - Addis")
    region_north = Branch("Region North")
    region_south = Branch("Region South")
    
    bole = Branch("Bole Branch")
    piassa = Branch("Piassa Branch")

    # Build the tree structure
    head_office.add_child(region_north)
    head_office.add_child(region_south)
    region_north.add_child(bole)
    region_south.add_child(piassa)

    # Add sample accounts
    acc1 = Account("Almaz", "CBE-1", 1000)
    acc2 = Account("Dawit", "CBE-2", 2000)
    acc3 = Account("Hanna", "CBE-3", 1500)
    
    bole.add_account(acc1)
    bole.add_account(acc2)
    piassa.add_account(acc3)

    # 2. Setup Graph (Transfers)
    # Adjacency list: Who has sent money to whom?
    transfers = {
        "CBE-1": ["CBE-2", "CBE-3"],
        "CBE-2": ["CBE-4"],
        "CBE-3": ["CBE-4"],
        "CBE-4": []
    }

    # 3. Print Results
    print("--- BANK HIERARCHY TOTALS ---")
    print(f"Total Bank Assets (Head Office): {head_office.total_balance()} ETB")
    print(f"Bole Branch Assets: {bole.total_balance()} ETB")

    print("\n--- TRANSFER REACHABILITY (BFS) ---")
    start_node = "CBE-1"
    reachable = bfs(transfers, start_node)
    print(f"Accounts reachable from {start_node}: {reachable}")