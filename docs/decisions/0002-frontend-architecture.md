# DW-004 · React frontend foundation

## Decision

Group work by business feature and use case. Keep the files for one workflow together. A flat technical folder structure would spread the same change across many directories. Strict Atomic Design folders would add categories before there is a need for them.

| Boundary | Responsibility |
| --- | --- |
| src/main.tsx | Mount React, Redux and the browser router |
| src/app | Compose routes, layouts and store. Lazy-load page modules. |
| src/features | Own use cases, API endpoints, components, hooks, types and colocated tests |
| src/shared | Own infrastructure and reusable controls without imports from business features |
| src/styles | Tailwind and common theme tokens |

Use the @/ alias for imports from src. Reuse a shadcn-style UI primitive before adding a new control. Compose primitives into common application components only for genuine reuse. Keep specialized UI with its owner. Expose only deliberate public contracts across feature boundaries.

When shared code needs something from a feature, it declares the contract and src/app supplies it. Signed-in API requests work this way: src/shared/api/sessionAccess.ts declares what they need, and the store passes in the login feature's client.

## Data and navigation

- Axios sends relative requests to /api/v1 with a bounded timeout and cancellation. RTK Query owns request state, caching and invalidation. The connection query discards cached results after unmount. Hide stale responses on failure and retain the last success time only.
- The Vite development server proxies /api/ and /swagger/ to the local backend. DEALWISE_API_ORIGIN stays in the server configuration. Vite preview and static deployment need a separate proxy and are outside this phase.
- Use Redux Toolkit slices for shared client state when needed. Keep local interaction state in components, form state in React Hook Form and filters in the URL when shareable. Avoid duplicating server data.
- Route layouts separate public, authenticated and admin screens as features arrive. The current system screen is public. Add authentication and route checks with the JWT feature. Backend authorization remains authoritative.
- Keep responsive states, visible focus, failure recovery and accessible status updates. Do not duplicate pricing rules on the client. Add forms, additional layouts, shared feedback controls and chart dependencies when a feature needs them.

## Local review

Run the backend and frontend as described in the README. Open / and verify the response. Use Check again and confirm a new network request. Open Swagger UI. A missing route should offer navigation home. To test failure without shutting down the API, block /api/v1/health in the browser network tools and retry. Unblock it and retry again. Confirm that stale response details disappear on failure.

The tests in src/features/system/ConnectionPage.test.tsx exercise these behaviours with a mocked HTTP client. Browser checks against the live local API complement them. Record acceptance in the testing register only after local user review.
