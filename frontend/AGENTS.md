# React and TypeScript

Follow the root agreement. Review fields, actions, navigation, validation, breakpoints and significant layouts with the user before implementation.

- Use functional components and hooks. Keep routing, layouts and providers in src/app. Colocate feature pages, components, hooks, api, types, validation and tests in src/features/<kebab-case>. Introduce folders on demand. Extract shared primitives under src/shared when a second use or design standard warrants it.
- Reuse inputs, buttons, form feedback, page layout and product presentation. Preserve native semantics, labels, focus, keyboard navigation and mobile layouts. Include loading, empty, failure, success and retry behaviour. Prevent accidental duplicate requests.
- Keep state local unless sharing is necessary. Separate view, request coordination, validation and transport. Centralize base URLs. React calls our API. Never embed provider secrets or reimplement monetary decisions in components.
- Strict TypeScript. No any, unsafe assertions, floating promises, hook violations, debug logging or undocumented suppression. Prefer one primary export per component file. Avoid duplicate types, nested ternaries and unexplained literals.
- Run npm run check from frontend. npm run format and npm run lint:fix write files, so restrict them to the approved scope. Check the diff. Use npm run test:watch during development.
- For every approved page capture observable interactions in named Vitest and Testing Library tests. Follow ../docs/development/testing.md. A fixture smoke test never counts as production coverage.
