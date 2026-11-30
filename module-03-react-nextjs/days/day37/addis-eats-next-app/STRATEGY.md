# Addis Eats - Rendering Strategy Documentation

| Route | Strategy | Why? |
| :--- | :--- | :--- |
| `/` | Static (SSG) | Restaurant overview information and brand details remain constant across builds. |
| `/menu` | ISR (1 Hour) | Menu data changes occasionally; instant edge response speed is prioritized via ISR. |
| `/menu/[id]` | Static via Params | All dish slugs are known at build time and pre-rendered using `generateStaticParams`. |
| `/cart` | Client (CSR) | Cart contents rely heavily on private consumer state stored locally in the browser. |
| `/checkout` | Dynamic (SSR) | Requires runtime evaluation of user authentication cookies and secure live pricing. |