## TeleBirr tip & split calculator.
Here is the complete solution for the TeleBirr tip & split calculator.
I have included descriptive comments for each step to explain the logic of the code.
## Explanation of key concepts used:
- Type Conversion (Number()): Essential because data from HTML inputs is always a string. If you don't convert it, bill + tip might result in text concatenation instead of addition.
- Control Flow (if/else): Used here for the "tiered" logic where the tip percentage changes based on the size of the bill.
- The switch Statement: Perfect for checking a single variable (paymentMethod) against multiple specific values. Don't forget the break keywords to prevent "fall-through."
- Template Literals: Using backticks makes the final console output much more readable and easier to format compared to using the old + joiner method.
## Mockup Screen
![Habesha Eatery Preview](./assets/output.jpg)