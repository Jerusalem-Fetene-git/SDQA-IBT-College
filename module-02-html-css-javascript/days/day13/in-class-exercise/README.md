## Habesha Eatery menu card
### Explanation of the Deliverable:
- The Box Model: We applied border-box globally so that the 320px width of our card includes the 16px padding without growing larger.
- CSS Variables: All colors and the padding amount are controlled by :root tokens. If you change --gold at the top, the top accent and the hover state update automatically.
- Pseudo-Element (::before): We injected the "ETB " text into the CSS. This keeps the currency label separate from the numerical data in the HTML.
- Pseudo-Class (:nth-child): This allowed us to stripe the list items without adding special "gray" classes to every other <li> in the HTML.
![Habesha Eatery Preview](./assets/mockup_screen.jpg)