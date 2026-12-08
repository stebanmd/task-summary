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

## Install

Prerequisite: .NET 10 SDK. From the repo root:

```bash
dotnet pack CLI -c Release -o artifacts
dotnet tool install --global --add-source ./artifacts TaskSummary.Cli
```

To install a newer build, bump `<Version>` in `CLI/TaskSummary.Cli.csproj`, pack again and run
`dotnet tool update --global --add-source ./artifacts TaskSummary.Cli`. Run `tsummary --version` to check which
build is installed.

To uninstall:

```bash
dotnet tool uninstall --global TaskSummary.Cli
```

This removes the `tsummary` command but keeps your saved tokens. To delete them too, remove the config folder listed
under [Usage](#usage).

## Usage

| Command | What it does |
|---|---|
| `tsummary` | Welcome screen with the version and the configuration status |
| `tsummary help` | Shows the help (from [`Docs/help/`](Docs/help/index.md), built into the tool) |
| `tsummary status` | Shows the configuration status |
| `tsummary config gh-token` | Saves your GitHub token |
| `tsummary config ai-token` | Saves your Anthropic API key |
| `tsummary config repo [owner/repo] [--project <number\|name>]` | Chooses the current repository and the project linked to it |
| `tsummary config gh-token\|ai-token\|repo --reset` | Removes that one setting |
| `tsummary config --reset` | Removes all settings, after a confirmation |
| `tsummary --version` (or `-v`) | Shows the installed version |

Run the `config` commands without a value and type the token at the hidden prompt, or pipe it in
(`gh auth token | tsummary config gh-token`). Passing it as an argument works too, but it then stays in
your shell history.

Tokens are saved only on your machine, readable by you alone (folder `700`, file `600`):

- macOS / Linux: `~/.config/task-summary/config.json` (or under `$XDG_CONFIG_HOME`)
- Windows: `%APPDATA%\task-summary\config.json`

`TSUMMARY_GITHUB_TOKEN` and `TSUMMARY_ANTHROPIC_API_KEY` take precedence over the saved tokens and are never
written to the config file, so a CI job can run Task Summary without one. `tsummary status` shows which variable
sets a token.

## Development

Prerequisites: .NET 10 SDK, VS Code with the recommended extensions, and optionally the GitHub CLI (`gh`).

```bash
cp .env.example .env
dotnet build
dotnet test
dotnet run --project CLI -- config gh-token
```

`.env` holds the Claude settings: `TSUMMARY_CLAUDE_MODEL`, `TSUMMARY_CLAUDE_EFFORT` (`low`, `medium`, `high`, `xhigh`
or `max`) and `TSUMMARY_CLAUDE_MAX_TOKENS`. The values in `.env.example` are built into the tool as defaults, so an
installed `tsummary` works from any folder. To change one, set it in a `.env` in the folder the CLI runs in, or as an
environment variable, which takes precedence over both. An invalid value stops the CLI with a message naming the
variable.

In VS Code:

| Action | How |
|---|---|
| Build | `Cmd+Shift+B` |
| Run tests | `Cmd+Shift+P` → **Tasks: Run Test Task** |
| Run the CLI | `Cmd+Shift+P` → **Tasks: Run Task** → **run-cli** (prompts for arguments) |
| Debug the CLI | F5 with the **CLI** launch configuration (loads `.env`) |

The CLI reads tokens from the config file above, so `run-cli` and F5 both use what `tsummary config` saved.

### Continuous integration

Every pull request to `main` runs `.github/workflows/ci.yml`: format check, build (warnings as errors) and tests.
Run `dotnet format` before pushing to fix formatting locally.

### Credentials

| Token | Save it with | Where to get it |
|---|---|---|
| Anthropic API key | `tsummary config ai-token` | [Claude Console](https://platform.claude.com), under API keys. A claude.ai Pro/Max subscription does **not** grant API access. |
| GitHub token | `tsummary config gh-token` | A [fine-grained personal access token](https://github.com/settings/personal-access-tokens) scoped to the test repo only, or `gh auth token`. |

Never commit real values: `.env` is gitignored, and only the template `.env.example` is tracked.

## Project layout

```
CLI/              TaskSummary.Cli: the tsummary tool (Spectre.Console.Cli commands in CLI/Commands/)
Specs/            TaskSummary.Specs: Reqnroll feature files and step definitions
Docs/help/        help shown by `tsummary help`, embedded in the tool
.vscode/          build, test and debug setup
```

## License

MIT, see [LICENSE](LICENSE).
