## Habesha Eatery menu
This solution transforms the "desktop-only" styling into a mobile-first, responsive, and animated layout.
- Viewport meta tag is included in the <head> to make mobile scaling work.
- Following the mobile-first strategy: define the small screen first, then use media queries to enhance.

Features of the Solution:
1. Mobile-First Design: By setting grid-template-columns: 1fr as the base, the site is automatically optimized for 360px phones without extra work.
2. Breakpoints: I used the industry-standard breakpoints mentioned in your slides (768px and 1024px) to gradually add complexity as screen space allows.
3. GPU-Accelerated Animation: I used transform (specifically translateY and scale) because, as noted on Slide 12, these properties are GPU-accelerated and do not trigger "janky" layout reflows.
4. Accessibility Compliance: The @media (prefers-reduced-motion: reduce) block ensures that users with vestibular (balance) disorders are not made ill by the card animations, which is a key requirement on Slide 14.

## Mockup screen
![Habesha Eatery Preview](./assets/mockup_screen.jpg)