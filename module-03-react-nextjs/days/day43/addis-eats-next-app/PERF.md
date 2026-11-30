# Performance Log — Addis Eats (Day 43)

- **LCP (Largest Contentful Paint):** Improved from `5.8s` to `1.6s` by switching raw image tags to `next/image` with correct resizing dimensions and applying `priority` exclusively to the hero section element.
- **CLS (Cumulative Layout Shift):** Reduced from `0.28` to `0.00` by implementing `next/font/google` (`display: "swap"`) and reserving structural container blocks for all images.
- **INP (Interaction to Next Paint):** Maintained under `100ms` by offloading scripts to `strategy="lazyOnload"`.