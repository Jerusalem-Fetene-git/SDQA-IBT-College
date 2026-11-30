#### Technical Review: The Account Registry
##### This script incorporates the Dictionary structure for O(1) lookups and a List-based Stack for transaction history and "undo" functionality.

### Key Technical Choices explained:
<b>1) Registry Dictionary (O(1))</b>: Per Page 13, we use a dictionary for the registry. This allows the bank to find one specific customer out of a million instantly without "scanning" (looping) through a list.

<b>2) History Stack (LIFO)</b>: Per Page 21, we use a Python list as a stack for _history. Using .append() and .pop() provides O(1) efficiency for managing the most recent transactions.

<b>3) Undo Logic</b>: By storing the type of transaction in the stack, we know exactly how to mathematically reverse it (subtracting a previous deposit or adding back a previous withdrawal).

<b>4) Scaling</b>: This structure is "Production Ready" for thousands of accounts because searching for a user doesn't get slower as the bank grows.

![alt text](image.png)
![alt text](image-1.png)
![alt text](image-2.png)
![alt text](image-3.png)
#### execute the registry.py script
![alt text](image-4.png)
