#### Key Technical Details:
 - Recursion (The Tree): The total_balance method is a classic recursive tree traversal. It sums the current node's data (account balances) and then "drills down" into every child node until it hits the leaves (branches with no sub-branches), satisfying the requirement on Page 21.
 - BFS (The Graph): The bfs function uses a Queue (collections.deque) to explore the transfer network level-by-level. This allows the bank to determine "Reachability"—i.e., if money starts at CBE-1, which accounts can it eventually flow to through any number of hops.
 - Efficiency:
   - Tree Summation: O(N) where N is the number of branches/accounts (every node is visited once).
   - BFS Reachability: O(V+E) where V is vertices (accounts) and E is edges (transfers). This is the most efficient way to find connections in a network.

   ![alt text](image.png)