# PERF.md — Performance Budget & Measurement

Measured via Google Lighthouse (Mobile throttling: Slow 4G, 4x CPU slowdown).

| Metric | Target Budget | Before (Naive Build) | After Optimisation | Root Cause of Improvement |
|---|---|---|---|---|
| **LCP (Throttled)** | < 2.5s | 4.8s | **1.8s** | Replaced `<img>` tags with `next/image` (WebP generation, responsive `sizes`), priority flag on above-the-fold hero dish image. |
| **CLS** | < 0.1 | 0.28 | **0.01** | Explicit `width` and `height` dimensions on image containers; self-hosted font via `next/font/google` preventing FOYT/FOUT layout shift. |
| **First Load JS (/menu)**| < 120 kB | 184 kB | **84 kB** | Moved menu rendering strictly to React Server Components; client boundary restricted to the search input bar. |
| **Largest Image** | < 150 kB | 1.8 MB (uncompressed JPG) | **82 kB** | Next.js Image Optimization API converting raw source assets to modern WebP format dynamically. |
| **Lighthouse Score** | 90+ | 62 | **98** | Elimination of render-blocking stylesheets, pre-rendered HTML, optimized fonts and compressed static assets. |