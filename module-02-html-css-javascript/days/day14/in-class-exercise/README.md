## Habesha Eatery landing page layout.
This exercise focuses on composing layouts: using CSS Grid for the main page skeleton and menu structure, while using Flexbox
for the navigation bar and the internal alignment of the menu cards.
## Key CSS Techniques employed:
1. Grid Skeleton: Using auto 1fr auto on the .page ensures the footer always stays at the bottom of the screen, even if there isn't much content.
2. The "Workhorse" (Flex: 1 / Auto Margin): Inside the cards, we use flex-direction: column. By setting margin-top: auto on the .price, we push it to the very bottom of the card regardless of how long the description text is.
3. Responsive Reflow: The repeat(auto-fit, minmax(220px, 1fr)) line is the "magic" that removes the need for media queries. It automatically calculates how many cards can fit in a row and wraps them when the screen gets narrow.
4. Positioning: By setting the card to relative and the badge to absolute, the badge is "anchored" to the card corner and floats over the image without affecting the layout flow.
### Mockup screen
![Habesha Eatery Preview](./assets/mockup_screen.jpg)