# TaskSummary

A small learning project: a .NET CLI that connects GitHub to Claude.

The goal is a proof of concept for a backend that delegates work to an AI model and lets the model call
backend functions (tool use). It is not meant to become a product.

## What it does (planned)

1. **Enrich thin tasks**: many GitHub issues or Project items have only a title. The CLI reads the repository
   content and asks Claude to draft a description, acceptance criteria, and open questions.
2. **Estimate**: Claude suggests a size in story points or hours and explains why.
3. **Triage agent**: the backend pulls issues through the GitHub API. Claude classifies them, drafts replies,
   and calls backend functions like `add_label` and `assign_user` to act on them.

## Stack

| Concern | Choice |
|---|---|
| Runtime | .NET 10 (pinned in `global.json`) |
| App | Console CLI in `CLI/` |
| AI | Claude via the official [Anthropic C# SDK](https://github.com/anthropics/anthropic-sdk-csharp) (`Anthropic` NuGet package) |
| GitHub | GitHub REST/GraphQL API |
| Tests | BDD with [Reqnroll](https://reqnroll.net) + xUnit in `Specs/` |
| Editor | VS Code (recommended extensions in `.vscode/extensions.json`) |

## Getting started

Prerequisites: .NET 10 SDK, VS Code with the recommended extensions, and optionally the GitHub CLI (`gh`).

```bash
cp .env.example .env    # then fill in the values (this file is gitignored)
dotnet build
dotnet test
dotnet run --project CLI
```

In VS Code:

| Action | How |
|---|---|
| Build | `Cmd+Shift+B` |
| Run tests | `Cmd+Shift+P` → **Tasks: Run Test Task** |
| Run the CLI | `Cmd+Shift+P` → **Tasks: Run Task** → **run-cli** (prompts for arguments) |
| Debug the CLI | F5 with the **CLI** launch configuration (loads `.env`) |

The `run-cli` task does not load `.env`; export the variables in your shell or use F5 when the CLI needs credentials.

### Continuous integration

Every pull request to `main` runs `.github/workflows/ci.yml`: format check, build (warnings as errors) and tests.
Run `dotnet format` before pushing to fix formatting locally.

### Credentials

| Variable | What it is | Where to get it |
|---|---|---|
| `ANTHROPIC_API_KEY` | Claude API key | [Claude Console](https://platform.claude.com), under API keys. A claude.ai Pro/Max subscription does **not** grant API access. |
| `GITHUB_TOKEN` | GitHub token | A [fine-grained personal access token](https://github.com/settings/personal-access-tokens) scoped to the test repo only, or `gh auth token`. |

Never commit real values. Only `.env.example` (with empty values) is tracked.

## Project layout

```
CLI/      TaskSummary.Cli: console app (entry point)
Specs/    TaskSummary.Specs: Reqnroll feature files and step definitions
.vscode/  build, test and debug setup
```

## License

MIT, see [LICENSE](LICENSE).
