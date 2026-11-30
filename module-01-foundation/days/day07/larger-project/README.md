#### Technical Review: The Account Registry
1) Is find(number) a single dict lookup? Yes, self.by_number.get(number) is a hashmap lookup, making it 
O(1). It does not matter if there are 10 accounts or 10 million; the speed remains the same.
2) Does undo_last() work? Yes, it uses a LIFO (Last-In, First-Out) stack. By popping the last item, we reverse the most recent action first, just like "Undo" in a text editor or browser.
3) Big-O Explanation:
   - <b>add()</b>: O(1). Dictionary insertion and list appending are both constant time operations.
   - <b>find()</b>: O(1). Dictionaries use hashing to jump directly to the data.
   - <b>list_all()</b>: O(n). Since we must build a new list containing every account, the work grows linearly with the number of accounts.

![alt text](image.png)
![alt text](image-1.png)
#### execute the script registry.py
![alt text](image-2.png)