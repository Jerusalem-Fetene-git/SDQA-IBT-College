##### Here is the enhanced Account Registry. This version incorporates a balance leaderboard (sorting), an O(logn) search (binary search), and a recursive transaction summation.
### Key Technical Explanations:
1) Sorting (top_by_balance): We use Python's built-in sorted() which uses Timsort O(nlogn)). The lambda tells Python specifically to look at the .balance attribute for comparison.
2) Binary Search: This implementation explicitly follows the divide-and-conquer logic (finding the middle, halving the range). It drops the search time from a linear scan O(n)) to logarithmic O(logn)). For a million accounts, it would take only ~20 steps.
3) Recursion: The total_transactions method follows the mandatory two-part structure:
   - Base Case: When the list is empty, return 0.
   - Recursive Case: Take the first number and add it to the result of calling the function again on the remaining numbers. This "shrinks" the problem with every call.

![alt text](image.png)
![alt text](image-1.png)
#### execute registry.py script
![alt text](image-2.png)