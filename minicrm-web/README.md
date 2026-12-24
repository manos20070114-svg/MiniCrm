# MiniCRM web (React + Vite)

Dark dashboard for the MiniCRM API.

## Run it
1. Start the API (`MiniCrm.Api`, profile **http** or **https**). It listens on `http://localhost:5251`.
2. In this folder:
   ```
   npm install
   npm run dev
   ```
3. Open http://localhost:5173

The dev server forwards every `/api/...` call to the API (see `vite.config.js`), so no CORS setup is needed.
If your API uses another port: `API_URL=http://localhost:1234 npm run dev` (PowerShell: `$env:API_URL="http://localhost:1234"; npm run dev`).

## Pages
| Page | Route | API |
|---|---|---|
| Dashboard | `/` | `GET /api/metrics` (Lesson 14) + contacts count |
| Contacts | `/contacts` | `GET/POST/PUT/DELETE /api/contacts` |
| Contact details + history | `/contacts/:id` | `GET /api/contacts/{id}`, `GET /api/notifications/{id}` |
| Send notification | `/send` | `POST /api/notifications` |

## Folder map
- `src/api/` all calls to the API (one `request` helper turns ProblemDetails into readable errors)
- `src/components/` layout, small UI pieces, the contact form
- `src/pages/` one file per page
- `src/styles.css` the whole theme (colours are CSS variables at the top)
