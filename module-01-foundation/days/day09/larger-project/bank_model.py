# bank_model.py
 # here is the implementation for bank_model.py.
# This final piece of the Foundation project models 
# the bank's organizational structure as a Tree and the money-flow between accounts as a Graph.
from collections import deque

# --- SUPPORTING CLASS FROM PREVIOUS DAYS ---
class Account:
    def __init__(self, owner, account_number, balance):
        self.owner = owner
        self.account_number = account_number
        self.balance = balance

# --- PART 1: THE BRANCH TREE (Hierarchy) ---
class Branch:
    def __init__(self, name):
        self.name = name
        self.children = []  # List of sub-branches (Child nodes)
        self.accounts = []  # List of Account objects

    def add_child(self, branch):
        """Adds a sub-branch to the hierarchy."""
        self.children.append(branch)

    def add_account(self, account):
        """Adds an account directly to this branch."""
        self.accounts.append(account)

    def total_balance(self):
        """
        Requirement: Recursive total_balance() that sums this 
        branch and all its sub-branches.
        """
        # Sum balances of accounts directly in this node
        total = sum(a.balance for a in self.accounts)
        
        # Recursively add balances from all sub-branches
        for child in self.children:
            total += child.total_balance()
            
        return total

# --- PART 2: THE TRANSFERS GRAPH (Connections) ---

def bfs(graph, start):
    """
    Requirement: BFS to find every account reachable from a starting point.
    Decoupled from the Tree to model a network of transfers.
    """
    seen = {start}
    queue = deque([start])
    reachable = []

    while queue:
        current = queue.popleft()
        reachable.append(current)
        
        # Get recipients for the current account
        for recipient in graph.get(current, []):
            if recipient not in seen:
                seen.add(recipient)
                queue.append(recipient)
    
    return seen

# --- PART 3: BUILDING THE MODEL (Requirements) ---

if __name__ == "__main__":
    # 1. Build a 3-level tree: Head Office -> Regions -> Branches
    head_office = Branch("Addis Bank Head Office")
    
    region_north = Branch("North Region")
    region_south = Branch("South Region")
    
    bole_branch = Branch("Bole Branch")
    piassa_branch = Branch("Piassa Branch")
    kazanchis_branch = Branch("Kazanchis Branch")

    # Connect the nodes
    head_office.add_child(region_north)
    head_office.add_child(region_south)
    region_north.add_child(bole_branch)
    region_north.add_child(kazanchis_branch)
    region_south.add_child(piassa_branch)

    # 2. Populate with accounts
    acc1 = Account("Almaz", "CBE-1", 1000)
    acc2 = Account("Dawit", "CBE-2", 2000)
    acc3 = Account("Hanna", "CBE-3", 1500)
    acc4 = Account("Samuel", "CBE-4", 500)

    bole_branch.add_account(acc1)
    bole_branch.add_account(acc2)
    kazanchis_branch.add_account(acc3)
    piassa_branch.add_account(acc4)

    # 3. Build a Transfers Graph (Adjacency List)
    # Models: CBE-1 paid CBE-2 and CBE-3. CBE-2 paid CBE-4, etc.
    transfers = {
        "CBE-1": ["CBE-2", "CBE-3"],
        "CBE-2": ["CBE-4"],
        "CBE-3": ["CBE-4"],
        "CBE-4": []
    }

    # --- OUTPUT & VERIFICATION ---
    print("--- BANK HIERARCHY (Tree) ---")
    print(f"Total Bank Assets (Head Office): {head_office.total_balance()} ETB")
    print(f"North Region Assets: {region_north.total_balance()} ETB")
    print(f"Bole Branch Assets: {bole_branch.total_balance()} ETB")

    print("\n--- TRANSFER REACHABILITY (Graph BFS) ---")
    start_acc = "CBE-1"
    reachable_set = bfs(transfers, start_acc)
    print(f"Money from {start_acc} can reach: {reachable_set}")