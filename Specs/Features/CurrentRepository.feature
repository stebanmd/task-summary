Feature: Current repository
  The current repository tells Task Summary which repository, and which project linked to it,
  the later commands work on. It is saved in the per-user config file.

  Scenario: Pick a repository and save it
    Given the token can read "acme/web"
    And the token can read "acme/api"
    And the terminal is interactive
    When I run "tsummary config repo" and pick "acme/web"
    Then the exit code is 0
    And the current repository is "acme/web"
    And the output contains "Current repository saved: acme/web"

  Scenario: Most recently pushed first, archived hidden
    Given the token can read "acme/web" pushed on "2026-11-30"
    And the token can read "acme/api" pushed on "2026-12-02"
    And the token can read the archived "acme/legacy"
    And the terminal is interactive
    When I run "tsummary config repo"
    Then the picker lists "acme/api" then "acme/web"
    And the picker does not list "acme/legacy"

  Scenario: The repository alias works
    Given the token can read "acme/web"
    When I run "tsummary config repository acme/web"
    Then the current repository is "acme/web"

  Scenario Outline: Failures exit with code 1 and save nothing
    Given <state>
    And the terminal is <terminal>
    When I run "<command>"
    Then the exit code is 1
    And the output contains "<message>"
    And no current repository is saved

    Examples:
      | command                         | terminal        | state                               | message                                  |
      | tsummary config repo acme       | not interactive | a GitHub token is saved             | Invalid repository: expected owner/repo. |
      | tsummary config repo acme/web   | not interactive | no GitHub token is saved            | Missing GitHub token.                    |
      | tsummary config repo acme/web   | not interactive | GitHub rejects the saved token      | Invalid GitHub token.                    |
      | tsummary config repo acme/ghost | not interactive | the token cannot read acme/ghost    | Repository not found: acme/ghost         |
      | tsummary config repo            | interactive     | the token reads only archived repos | No repositories.                         |
      | tsummary config repo            | not interactive | a GitHub token is saved             | Missing repository: expected owner/repo. |

  Scenario: Saving keeps the tokens
    Given the saved GitHub token is "fake-gh-111"
    And the saved AI token is "fake-ai-keep"
    And the token can read "acme/web"
    When I run "tsummary config repo acme/web"
    Then the saved GitHub token is "fake-gh-111"
    And the saved AI token is "fake-ai-keep"

  Scenario: Pick a project from the list
    Given the token can read "acme/web"
    And "acme/web" is linked to project "Roadmap" #3 and project "Bugs" #7
    And the terminal is interactive
    When I run "tsummary config repo acme/web" and pick "Roadmap (#3)"
    Then the picker lists "Roadmap (#3)", "Bugs (#7)" and "No project" in that order
    And the current repository is "acme/web" with project #3

  Scenario: Choose "No project"
    Given the token can read "acme/web"
    And "acme/web" is linked to project "Roadmap" #3 and project "Bugs" #7
    And the terminal is interactive
    When I run "tsummary config repo acme/web" and pick "No project"
    Then the current repository is "acme/web" with no project
    And the output contains "Current repository saved: acme/web (no project)"

  Scenario: A repository with no linked projects is saved without one
    Given the token can read "acme/api"
    And "acme/api" has no linked projects
    And the terminal is interactive
    When I run "tsummary config repo acme/api"
    Then the output contains "No projects linked to acme/api."
    And the current repository is "acme/api" with no project

  Scenario Outline: The project option matches by number or by title
    Given the token can read "acme/web"
    And "acme/web" is linked to project "Roadmap" #3 and project "Bugs" #7
    And the terminal is not interactive
    When I run "tsummary config repo acme/web --project <value>"
    Then the current repository is "acme/web" with project #<number>

    Examples:
      | value   | number |
      | 3       | 3      |
      | Roadmap | 3      |
      | roadmap | 3      |
      | bugs    | 7      |

  Scenario Outline: Project failures exit with code 1 and save nothing
    Given the token can read "acme/web"
    And "acme/web" is linked to project "Roadmap" #3 and project "Roadmap" #7
    When I run "<command>"
    Then the exit code is 1
    And the output contains "<message>"
    And no current repository is saved

    Examples:
      | command                                         | message                                  |
      | tsummary config repo acme/web --project Backlog | Project not found: Backlog               |
      | tsummary config repo acme/web --project 99      | Project not found: 99                    |
      | tsummary config repo acme/web --project roadmap | Ambiguous project: roadmap (#3, #7)      |
      | tsummary config repo --project 3                | Missing repository: expected owner/repo. |

  Scenario: Non-interactive, repository only, saved without project
    Given the token can read "acme/web"
    And "acme/web" is linked to project "Roadmap" #3
    And the terminal is not interactive
    When I run "tsummary config repo acme/web"
    Then the exit code is 0
    And the current repository is "acme/web" with no project
    And the output contains "Current repository saved: acme/web (no project)"

  Scenario: The success line names the project
    Given the token can read "acme/web"
    And "acme/web" is linked to project "Roadmap" #3
    When I run "tsummary config repo acme/web --project 3"
    Then the output contains "Current repository saved: acme/web · Roadmap (#3)"
