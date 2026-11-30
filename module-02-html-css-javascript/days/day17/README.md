## Habesha Eatery order module
This exercise demonstrates the use of Rest Parameters, Higher-Order Functions, Closures, and Function Composition.
 Why this works (The Concepts):
1. Rest Parameters (...prices): Allows subtotal to handle an order with two items or twenty items without changing the code.
2. Higher-Order Function (discountBy): Instead of writing a new math formula every time you have a different discount, you "manufacture" a function (like memberOff) tailored to a specific rate.
3. Closure (orderNo): Because orderNo is defined inside makeReceiptMaker but used by the returned function, it stays "alive" in memory. This allows the system to remember that the next order is #2 even after the first function call is finished.
4. Pure Functions: withVat and toETB are predictable and easy to test because they don't rely on or change any external variables.

## Mockup Screen
### folder and file create
![Habesha Eatery Preview](./assets/create_folder_and_files.jpg)
### pushing the created folder and files
![Habesha Eatery Preview](./assets/upload.jpg)
### running the module
![Habesha Eatery Preview](./assets/running_module.jpg)