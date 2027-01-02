# Contributing to DealWise

Start with the [local setup guide](docs/development/local-setup.md) and [engineering standards](docs/development/standards.md).

1. Choose a [feature](.github/ISSUE_TEMPLATE/feature-request.yml), [bug](.github/ISSUE_TEMPLATE/bug-report.yml) or [technical task](.github/ISSUE_TEMPLATE/technical-task.yml). Agree on the task ID, scope, acceptance examples and impact before coding.
2. After approval, branch from current `dev` using the [Git workflow](docs/development/git-workflow.md). Keep changes focused and use synthetic examples.
3. Run applicable checks and demonstrate the change locally. Follow the [testing guide](docs/development/testing.md) for accepted behaviour. Follow the [database guide](database/README.md) before persistence work.
4. Obtain approval for commits and publication. Open a [pull request](.github/pull_request_template.md) against `dev` after publication is authorized. Include the task ID, linked issue, test results and any limitations.
5. Wait for merge approval. Verify the merged result and record completion before requesting branch cleanup.

Never include personal data, credentials or unredacted provider responses in issues, screenshots, commits or logs.
