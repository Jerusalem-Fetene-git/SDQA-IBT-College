# Habesha Eatery - Reservation and Menu Page

A fully accessible, SEO-optimized single-page website for **Habesha Eatery**, an authentic Ethiopian restaurant located in Bole, Addis Ababa. This project was developed as part of the **IBT College CodeOps Full Stack Software Development** program (Module 02, Day 12).

## Habesha Ma'ed
![Habesha Eatery Preview](./assets/habesha_maed.jfif)


## Technical Features
This project demonstrates mastery of advanced HTML5 concepts:

### 1. Advanced Forms and Validation
*   **Specific Input Types:** Uses `type="tel"`, `type="number"`, and `type="date"`.
*   **Regex Validation:** The phone number field is restricted to the Ethiopian format (`09xxxxxxxx`) using the `pattern="09[0-9]{8}"` attribute.
*   **Data Constraints:** Guest count is strictly limited between 1 and 20 using `min` and `max`.
*   **Accessibility:** All inputs are paired with `<label>` elements and utilize `aria-describedby` for helpful hints.

### 2. Semantic Data Tables
*   **Structure:** Utilizes `<thead>`, `<tbody>`, and `<caption>`.
*   **Accessibility:** Implements `scope="col"` and `scope="row"` to ensure screen readers can navigate complex data relationships.
*   **Layout:** Demonstrates the use of `rowspan` to group menu categories efficiently.

### 3. Accessible and Performant Media
*   **Responsive Images:** Images include descriptive `alt` text for screen readers.
*   **Lazy Loading:** Both the hero image and the Google Maps `<iframe>` use `loading="lazy"` to improve initial page load speed.
*   **Secure Embedding:** The map `<iframe>` is protected with a `sandbox` attribute and includes a descriptive `title`.

### 4. SEO and Social Sharing
*   **Meta Tags:** Custom meta descriptions and unique page titles.
*   **Open Graph:** Includes `og:title`, `og:description`, and `og:image` tags to ensure the page looks professional when shared on social media.

### 5. Accessibility (A11y)
*   **Landmarks:** Built using semantic tags: `<header>`, `<nav>`, `<main>`, and `<footer>`.
*   **Skip Link:** Includes a "Skip to main content" link for keyboard and screen-reader users.
*   **Keyboard Navigation:** Fully operable via `Tab`, `Space`, and `Enter`.

## Project Structure
```text
.
├── index.html          # Main HTML document
├── assets/             # Folder for all media
│   ├── habesha_maed.jfif  # Header logo
│   ├── habesha.jfif       # Hero image
│   ├── hero-preview.jpg   # Social media preview image
│   └── screenshot.png     # Project screenshot for README
└── README.md           # Project documentation
