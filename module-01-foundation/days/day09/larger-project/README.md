#### Technical Explanations:
1) Why a Tree for Branches?

Branches follow a strict hierarchy where each branch has exactly one parent. Recursion is the natural way to process this because a "Region" is just a smaller "Bank," and a "Branch" is a smaller "Region."

2) Why a Graph for Transfers?

Unlike branches, money transfers are not hierarchical. Any account can pay any other account, creating a "web" or network. This may include cycles (A pays B, B pays A), which a Tree cannot model.

3) Recursive logic:

The total_balance method has a base case (branches with no children) and a recursive step (adding child totals). This allows the Head Office to calculate the entire bank's balance with a single call.

4) BFS Reachability:

The BFS ensures we don't get stuck in infinite loops (using the seen set) and finds the shortest path of transfers to any other account in the network.

![alt text](image.png)
![alt text](image-1.png)
#### execute the bank_model.py script
![alt text](image-2.png)