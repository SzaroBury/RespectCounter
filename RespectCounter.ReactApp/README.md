# RespectCounter React app

The browser UI for browsing public figures and their activities, and interacting with the API.

## What belongs here

React pages, reusable components, UI state/providers, API client functions, and frontend assets belong here. Business rules and database access belong in the backend.

## Dependencies

The app communicates with the API over HTTP using `/api` routes. In development, Vite proxies `/api` to `VITE_API_URL` (defaults to `http://localhost:8080`); the Compose Nginx config also proxies `/api` to the API service.

## Structure and conventions

- `src/Pages/` contains route-level pages, grouped by feature.
- `src/components/` contains shared UI components.
- `src/services/` contains feature-specific API calls.
- `src/utils/providers/` and `src/utils/interceptors/` contain shared auth, notification, and Axios behavior.

For example, `src/services/personService.js` exports person API calls using the shared Axios client from the refresh interceptor. Keep endpoint calls in the corresponding service instead of embedding them in reusable UI components.

## How to extend

1. Add a page or component under the relevant feature folder.
2. Add API calls to the matching module in `src/services/`.
3. Register or connect the page through the existing page-rendering and routing setup.
4. Run `npm run build` to check the production bundle.

## Scripts and tests

Available scripts are `npm run dev`, `npm run build`, and `npm run preview`. `src/App.test.js` exists, but `package.json` does not currently define a test script.

See the [root README](../README.md) for full-stack setup and the API URL configuration.
