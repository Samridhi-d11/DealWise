# Git workflow

DealWise uses simplified Git Flow. Keep approved development work on `dev` and promote a tested release to `main` through a separately approved pull request. Both branches are permanent. Never develop directly on either branch.

## Plan and track

Give each task a unique DW identifier. Keep it stable across the issue, acceptance cases and PR. GitHub assigns its own issue number. For example, DW-006 could be tracked by issue #31.

Use [issue forms](../../.github/ISSUE_TEMPLATE/) for features, defects and technical work. Assign a milestone matching the [roadmap](../ROADMAP.md) phase and a type label such as `enhancement`, `bug` or `documentation`. Group setup work under Phase 0. Use a GitHub Projects board grouped by Status and filtered by milestone. Track one issue per task and link its PR.

| Status | Move here when |
| --- | --- |
| Backlog | A request is recorded |
| Ready | Scope, dependencies, examples and implementation are approved |
| In Progress | Work starts on the topic branch |
| Local Review | Checks pass and local review steps are available |
| Changes Requested | Feedback requires another implementation and review cycle |
| Approved | The user accepts the local result |
| Regression Testing | Accepted cases are recorded and verified |
| Merged | The approved PR lands on its target branch |
| Done | The target commit and checks are verified and the issue is closed |

Board updates are manual. Record failed checks and return to In Progress for corrections. User acceptance, commit, publication, merge and deletion each need authorization.

## Branches

Use `<type>/short-description` with a lowercase kebab-case description and no ticket number. Confirm the working tree is clean and the base is current. Stop on unexpected divergence. The following example starts a workflow change after approval.

```sh
git status -sb
git fetch origin
git switch dev
git merge --ff-only origin/dev
git switch -c setup/git-workflow
```

| Prefix | Scope |
| --- | --- |
| setup/ | Infrastructure and configuration |
| feature/ | New user behaviour |
| fix/ | Development defects |
| refactor/ | Internal restructuring |
| docs/ | Documentation |
| test/ | Dedicated test coverage |
| hotfix/ | Urgent released defects only |

For an approved hotfix, branch from `main`, target `main` and follow with a separate synchronization PR into `dev`. Release and hotfix work require explicit approval.

## Review and commit

Run the relevant [local checks](local-setup.md). For frontend work use `npm run check` and `npm run build` in frontend. For backend work build and test the solution. Verify affected integrations and follow the [acceptance process](testing.md). For documentation and templates, verify paths, links, syntax and example commands. Record omissions. A failed relevant check blocks merging.

Review `git status --short`, `git diff` and `git diff --check`. Inspect new files separately. Stage explicit paths, then inspect `git diff --cached` and run `git diff --cached --check`. Check for secrets, generated output and unrelated changes.

Use Conventional Commits with an optional scope. Choose feat, fix, refactor, test, docs, chore, build, perf, style or ci as appropriate. Keep each commit independently understandable. For example, `chore(repo): add issue forms and a pull request checklist`. Keep migration artifacts together. Never backdate, force push or rewrite published history.

## Publish and integrate

1. After push approval, publish only the topic branch. Open an authorized PR titled `[DW-006] Establish Git workflow` for this task, targeting `dev`. Use the [PR checklist](../../.github/pull_request_template.md). Include `Refs #31` with the actual issue number when available.
2. Confirm the base, inspect all changes and record results. If the base changed, review the differences and rerun affected checks. Obtain approval before merging changes from the base into a shared branch.
3. After merge approval, choose **Create a merge commit** to preserve individual commits. Verify the target branch contains the topic head, rerun affected checks and close the linked issue after verification.
4. Delete the merged topic branch locally and remotely only with cleanup approval. Preserve unmerged work. Correct published regressions through a reviewed fix or revert PR.

## GitHub setup

GitHub reads [issue and pull request templates](https://docs.github.com/en/communities/using-templates-to-encourage-useful-issues-and-pull-requests/about-issue-and-pull-request-templates) from the default branch. While templates exist only on a topic branch or dev, copy the issue prompts into a blank issue and paste the PR checklist into the description. Select the base explicitly.

Publishing issues, milestones, labels and the board requires separate authorization. Branch protection, automated checks and deployments are deferred. Use the manual review process until those decisions change.
