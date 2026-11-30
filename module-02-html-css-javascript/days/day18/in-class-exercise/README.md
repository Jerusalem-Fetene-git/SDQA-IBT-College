## Addis Market Order Summary
Here is the solution for the Addis Market order summary exercise.
This solution is split into the three files requested:
- pricing.js,
- orders.js, and
- summary.js.

## Discussion
- Modules: Used export in pricing.js and import in summary.js.
- Destructuring: Used in calculateOrderTotal ({ price, qty }) and the grand total reduce ({ total }).
- Spread Operator: Used in the map function (...order) to create a new object while adding the total property (preserving immutability).
- Map/Filter/Reduce:
  - map: Added the calculated total to each order object.
  - filter: Removed orders that didn't meet the 500 ETB threshold.
  - reduce: Summed up the totals into a single grand total value.
- Formatting: Used the format function to ensure the output matches the "ETB" requirement.
![Addis Market Order Summary](./assets/create-folder.jpg)
![Addis Market Order Summary](./assets/run-js.jpg)