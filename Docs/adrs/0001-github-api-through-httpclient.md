# 0001 - The GitHub client uses HttpClient and System.Text.Json, with no new package

- Date: 2026-12-04
- Spec: 0001-choose-current-repository
- Status: accepted

## Context
Specs 0001 and 0002 need to list the repositories a token can read (GitHub REST) and the Projects linked to a
repository (GitHub GraphQL). The specs ask for a small GitHub client interface faked in the scenarios, but did not
say which library the real client uses.

## Options considered
- A: `HttpClient` + `System.Text.Json` — no new package, two small calls, unit-tested against a stub
  `HttpMessageHandler`; the JSON shapes are written by hand.
- B: `Octokit` + `Octokit.GraphQL` — official typed clients, two new dependencies, a heavy GraphQL client and
  awkward stub-handler tests.

## Decision
A: "HttpClient + System.Text.Json".

## Consequences
`CLI/GitHub/GitHubClient` calls `https://api.github.com` directly and maps the few fields it needs. Moving to
Octokit later only touches that class, because commands depend on the `IGitHubClient` interface.
