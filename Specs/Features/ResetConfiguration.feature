Feature: Reset configuration
  Saved settings can be removed one at a time, or all at once after a confirmation.

  Background:
    Given the saved GitHub token is "fake-gh-111"
    And the saved AI token is "fake-ai-222"
    And the config has acme/web with project "Roadmap" #3

  Scenario: Reset everything after confirming
    Given the terminal is interactive
    And I will type "y"
    When I run "tsummary config --reset"
    Then the exit code is 0
    And the output contains "This removes your GitHub token, AI token and current repository."
    And the output contains "All settings removed."
    And no GitHub token is saved
    And no AI token is saved
    And no current repository is saved

  Scenario: Declining the confirmation keeps everything
    Given the terminal is interactive
    And I will type "n"
    When I run "tsummary config --reset"
    Then the exit code is 1
    And the output contains "Reset cancelled."
    And the saved GitHub token is "fake-gh-111"
    And the saved AI token is "fake-ai-222"
    And the current repository is "acme/web" with project #3

  Scenario: Confirm the reset by piping the answer
    Given "y" is piped into tsummary
    When I run "tsummary config --reset"
    Then the exit code is 0
    And no GitHub token is saved

  Scenario: Without an answer nothing is reset
    When I run "tsummary config --reset"
    Then the exit code is 1
    And the output contains "Reset cancelled."
    And the saved GitHub token is "fake-gh-111"

  Scenario: Reset everything fixes a config file that is not valid JSON
    Given the config file contains "{ not json"
    And "y" is piped into tsummary
    When I run "tsummary config --reset"
    Then the exit code is 0
    And no GitHub token is saved

  Scenario: Config without a command or --reset changes nothing
    When I run "tsummary config"
    Then the exit code is 1
    And the output contains "tsummary config --help"
    And the saved GitHub token is "fake-gh-111"

  Scenario: Reset the GitHub token only
    When I run "tsummary config gh-token --reset"
    Then the exit code is 0
    And the output contains "GitHub token removed."
    And no GitHub token is saved
    And the saved AI token is "fake-ai-222"
    And the current repository is "acme/web" with project #3

  Scenario: Reset the AI token only
    When I run "tsummary config ai-token --reset"
    Then the exit code is 0
    And the output contains "AI token (Anthropic) removed."
    And no AI token is saved
    And the saved GitHub token is "fake-gh-111"

  Scenario: Reset the current repository only
    When I run "tsummary config repo --reset"
    Then the exit code is 0
    And the output contains "Current repository removed."
    And no current repository is saved
    And the saved GitHub token is "fake-gh-111"
    And the saved AI token is "fake-ai-222"

  Scenario Outline: --reset with a value is rejected and changes nothing
    When I run "<command>"
    Then the exit code is 1
    And the output contains "<message>"
    And the output does not contain "fake-gh-new"
    And the saved GitHub token is "fake-gh-111"
    And the current repository is "acme/web" with project #3

    Examples:
      | command                                     | message                                       |
      | tsummary config gh-token fake-gh-new --reset | Pass either a token or --reset, not both.     |
      | tsummary config repo acme/api --reset       | Pass either a repository or --reset, not both. |
      | tsummary config repo --reset --project 3    | Pass either a repository or --reset, not both. |
