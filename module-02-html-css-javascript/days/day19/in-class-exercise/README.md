## Addis Market shopping list
Here is the complete solution for the Addis Market shopping list.
The core of this exercise is the "State? Render" loop: you update the JavaScript array first, and then one single
function redraws the entire UI to match that data.

## Description:
- State-then-render: Every interaction modifies the items array and calls render().
- Form Validation: Used .trim() and an if check to prevent empty items.
- Unique IDs: Used Date.now() to ensure every item has a unique identifier for searching/filtering.
- Event Delegation: Only one event listener is attached to the #list (the parent), handling clicks for both new and old items.
- Immutability/Data Safety: Used .filter() to create a new array when deleting, and .find() to locate items for toggling.
![Addis Market shopping list ](./assets/add_item.png)
![Addis Market shopping list](./assets/display_item.png)
