# Task Summary help

Task Summary connects your GitHub issues to Claude: it drafts details for title-only tasks and estimates them.

## Commands

    tsummary                      Show the version and what is configured
    tsummary help                 Show this help
    tsummary status               Show what is configured
    tsummary config gh-token      Save your GitHub token
    tsummary config ai-token      Save your Anthropic API key
    tsummary config repo [owner/repo] [--project <number|name>]
                                  Choose the current repository and its project
    tsummary config gh-token --reset
                                  Remove your GitHub token
    tsummary config ai-token --reset
                                  Remove your Anthropic API key
    tsummary config repo --reset
                                  Remove the current repository and its project
    tsummary config model|effort|max-tokens <value>
                                  Choose the Claude model, effort or max tokens
    tsummary config --reset       Remove all settings (asks for confirmation)
    tsummary --version            Show the installed version (also -v)

## Saving tokens

Run `tsummary config gh-token` or `tsummary config ai-token` without a value and type the token
at the hidden prompt, or pipe it in (for example `gh auth token | tsummary config gh-token`).
You can pass it as the last argument instead, but then it stays in your shell history.

Tokens are saved only on your machine, readable by you alone:

- macOS / Linux: `~/.config/task-summary/config.json` (or under `$XDG_CONFIG_HOME`)
- Windows: `%APPDATA%\task-summary\config.json`

`TSUMMARY_GITHUB_TOKEN` and `TSUMMARY_ANTHROPIC_API_KEY` take precedence over the saved tokens and are never
written to the config file, so a CI job can run Task Summary without one. `tsummary status` shows which variable
sets a token.

## Choosing the current repository

Run `tsummary config repo` (or `tsummary config repository`) to pick, from the repositories your GitHub token
can read, the one Task Summary works on, then one of the open projects linked to it (or "No project").

In scripts, pass it instead: `tsummary config repo owner/repo --project <number|name>`. The project is
matched by its number, or by its exact title ignoring case. Without `--project`, a non-interactive run
saves the repository with no project.

## Claude settings

    tsummary config model <name>       default claude-sonnet-5-5
    tsummary config effort <level>     low, medium, high, xhigh or max; default high
    tsummary config max-tokens <n>     default 16000

They are saved in the same config file as the tokens. Add `--reset` to go back to the default.
For a one-off run, `TSUMMARY_CLAUDE_MODEL`, `TSUMMARY_CLAUDE_EFFORT` and `TSUMMARY_CLAUDE_MAX_TOKENS` win over the
saved values. `tsummary status` shows each value and where it comes from.

## Removing settings

Add `--reset` to a `config` command to remove what it saved: `tsummary config gh-token --reset`,
`tsummary config ai-token --reset`, `tsummary config repo --reset` or `tsummary config model --reset`.
The other settings are kept.

`tsummary config --reset` removes everything, after you answer `y` to the confirmation. In scripts, pipe
the answer in: `echo y | tsummary config --reset`. It also clears a config file that is no longer valid JSON.

Get a GitHub token at https://github.com/settings/personal-access-tokens and an Anthropic API key
at https://platform.claude.com (a claude.ai subscription does not include API access).
