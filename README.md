# DealWise

DealWise is a planned shopping assistant for comparing exact product variants across merchants in India. It will distinguish money due at checkout from estimated cashback and rewards. The proposed stack is React, TypeScript, ASP.NET Core and MySQL.

## Mentor review · Phase 0.1

The dev branch contains the engineering agreement and frontend quality checks. This milestone has no production UI, running backend or database schema. No API keys or database setup are needed to review it.

| Review item | Evidence |
| --- | --- |
| Approval, scope and release boundaries | [Agent agreement](AGENTS.md) |
| Engineering conventions and size limits | [Review standards](docs/development/standards.md) |
| Stack-specific instructions | [React](frontend/AGENTS.md), [.NET](backend/AGENTS.md), [MySQL](database/AGENTS.md) |
| Accepted workflows and regression policy | [Testing and acceptance register](docs/development/testing.md) |
| Development milestones | [Draft roadmap](docs/ROADMAP.md) |
| Quality tooling | [ESLint](frontend/eslint.config.js), [Prettier](frontend/.prettierrc.json), [TypeScript](frontend/tsconfig.json) |
| DW-001 test evidence | [Keyboard interaction smoke test](frontend/tests/tooling.test.tsx) |

## Reproduce the checks

Use Node.js 24 with npm 11. From a fresh checkout of dev run these commands.

```sh
cd frontend
npm ci
npm run check
```

The check runs Prettier verification, ESLint with zero warnings allowed, strict TypeScript and Vitest. A failure exits with a nonzero status. Run `npm run test:watch` during development, `npm test` for a single test run or `npm run format` to rewrite formatting. In PowerShell use `npm.cmd` if script execution is restricted.

The test renders a small fixture and checks that keyboard activation changes its accessible state. It verifies the test environment only. Approved production pages will receive individual behaviour tests. These are local checks. Hosted CI, visual snapshots and a runnable application are outside this milestone.

## How to follow progress

Review the [dev commit history](https://github.com/Samridhi-d11/DealWise/commits/dev/) and [changes against main](https://github.com/Samridhi-d11/DealWise/compare/main...dev). Each feature requires local user review and a recorded regression check before moving forward. Commits and pushes require independent approval.
