# Task Summary help

Task Summary connects your GitHub issues to Claude: it drafts details for title-only tasks and estimates them.

## Commands

    tsummary                      Welcome screen with an interactive menu
    tsummary help                 Show this help
    tsummary config gh-token      Save your GitHub token
    tsummary config ai-token      Save your Anthropic API key
    tsummary config repo [owner/repo] [--project <number|name>]
                                  Choose the current repository and its project
    tsummary --version            Show the installed version (also -v)

## Saving tokens

Run `tsummary config gh-token` or `tsummary config ai-token` without a value and type the token
at the hidden prompt, or pipe it in (for example `gh auth token | tsummary config gh-token`).
You can pass it as the last argument instead, but then it stays in your shell history.

Tokens are saved only on your machine, readable by you alone:

- macOS / Linux: `~/.config/task-summary/config.json` (or under `$XDG_CONFIG_HOME`)
- Windows: `%APPDATA%\task-summary\config.json`

## Choosing the current repository

Run `tsummary config repo` (or `tsummary config repository`) to pick, from the repositories your GitHub token
can read, the one Task Summary works on, then one of the open projects linked to it (or "No project").

In scripts, pass it instead: `tsummary config repo owner/repo --project <number|name>`. The project is
matched by its number, or by its exact title ignoring case. Without `--project`, a non-interactive run
saves the repository with no project.

Get a GitHub token at https://github.com/settings/personal-access-tokens and an Anthropic API key
at https://platform.claude.com (a claude.ai subscription does not include API access).
