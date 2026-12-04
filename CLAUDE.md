# CLAUDE.md

Guidance for Claude Code in this repository. Read `README.md` for the product context.

## Project in one paragraph

TaskSummary is a short learning POC: a .NET 10 CLI that reads GitHub issues/Project items, asks Claude to enrich
title-only tasks and estimate them (story points or hours), and runs a triage agent where Claude calls backend
functions (`add_label`, `assign_user`, ...) through tool use. Keep it small. Prefer the simplest thing that works
over production patterns (no microservices, no DI frameworks, no database unless a feature needs one).

## Commands

```bash
dotnet build                      # build the solution (TaskSummary.slnx)
dotnet test                       # run Reqnroll/xUnit specs
dotnet format                     # apply .editorconfig style; CI fails on any diff or warning (`--verify-no-changes`)
dotnet run --project CLI -- <args>
dotnet pack CLI -c Release -o artifacts && dotnet tool install --global --add-source ./artifacts TaskSummary.Cli
```

In VS Code the same commands are the `build`, `test` and `run-cli` tasks in `.vscode/tasks.json`.

## Layout

- `CLI/` the `tsummary` .NET tool, project `TaskSummary.Cli`. Spectre.Console.Cli commands live in `CLI/Commands/`;
  `TaskSummaryApp.Create(console, store, standardInput)` builds the app for both `Program.cs` and the specs.
- `Specs/` Reqnroll + xUnit project `TaskSummary.Specs`. Feature files in `Specs/Features/`, step definitions in
  `Specs/Steps/`. `Specs/Support/CliDriver` runs the app against a Spectre `TestConsole` and a temp config folder.
- `Docs/help/` Markdown printed by `tsummary help`, embedded in the tool.

## How we work

- **BDD first.** Every new behavior starts as a Gherkin scenario in `Specs/Features/`, then step definitions, then code.
  Scenarios describe behavior in business language, not implementation.
- **No real network in specs.** GitHub and Claude are reached through small interfaces so specs can use fakes.
  Calls to the real APIs cost money and are only made when running the CLI by hand.
- **Claude integration**: use the official `Anthropic` NuGet package (`AnthropicClient`), never raw HTTP or
  third-party wrappers. Default model `claude-sonnet-5-5`. Backend actions are exposed to Claude as tools
  (Messages API tool use); the tool handlers live in our code and validate every input before acting on GitHub.
- **Git**: Claude never runs `git add`, `git commit` or `git push`. Suggest a Conventional Commits message
  (`feat:`, `fix:`, `chore:`, `docs:`, `test:`) instead and let the owner commit.

## Secrets and public repo rules

This repository is public.

- Never write a real key, token, repo-private URL, or personal data into any tracked file, test, fixture, or log.
- The CLI stores credentials only in the per-user config file written by `tsummary config`
  (`~/.config/task-summary/config.json`, mode `600`), never inside the repo. Specs use a temp folder instead.
- Sample tokens in specs are obviously fake (`fake-gh-…`, `fake-ai-…`), never real-looking prefixes like `ghp_`
  or `sk-ant-`, so secret scanners stay quiet.
- Do not print secrets or full HTTP headers to the console or logs.
- Test fixtures use invented data (fake repos, fake users), never copies of real issues.
- Before suggesting a commit, check `git status` for anything that looks like a secret.
