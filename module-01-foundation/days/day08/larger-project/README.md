### Here is the implementation for the Searchable & Rankable Account Registry.
#### This version includes a manual implementation of Binary Search, a balance leaderboard using 
#### Timsort, and a Recursive helper to sum transaction totals.

### Key Technical Details:
1) Efficiency of Search: By using Binary Search, find_by_number operates at O(logn). This means even if the registry grew to 1,000,000 accounts, it would find the correct one in about 20 checks.
2) Recursion Structure: The recursive_sum function follows the strict two-part rule:
   - Base Case: if not numbers: return 0 (stops the recursion).
   - Recursive Case: numbers[0] + recursive_sum(numbers[1:]) (shrinks the list toward the base case).
3) Timsort: The top_by_balance method uses Python's sorted(), which is an O(nlogn)
 algorithm, making it efficient for ranking large lists of accounts.
4) No Loops for Search: Per the instructions on Page 6, the find_by_number method avoids for loops or the in operator, relying entirely on the divide-and-conquer logic of Binary Search.
![alt text](image.png)
![alt text](image-1.png)
#### executing the script
![alt text](image-2.png)