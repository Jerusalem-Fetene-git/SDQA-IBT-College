## 📁 Project folder Structure

```text
├── lib/
│   ├── format.js               # Shared Intl formatters (ETB, Addis DateTime, Relative)
│   └── csv.js                  # Robust CSV serializer (RFC-compliant) & Blob downloader
├── app/
│   ├── layout.jsx              # Global root layout with Tailwind CSS
│   ├── api/
│   │   └── orders/
│   │       └── [id]/
│   │           └── stream/
│   │               └── route.js # SSE streaming route handler with simulation
│   └── track/
│       └── [id]/
│           ├── DeliveryMap.jsx # Leaflet map with courier & destination pins + auto-bounds
│           ├── MapPanel.jsx    # Dynamic import with ssr:false and CLS-prevention skeleton
│           └── page.jsx        # Complete tracking dashboard, status badges, & CSV export