Feature: Welcome
  Running tsummary without arguments shows the tool name and version, what is configured,
  and how to see the commands. It never prompts.

  Scenario: Welcome with nothing configured
    When I run "tsummary"
    Then the exit code is 0
    And the output contains "Welcome to Task Summary"
    And the output contains the tool version
    And the output shows "GitHub token" as "not set"
    And the output shows "AI token" as "not set"
    And the output contains "tsummary help"

  Scenario: The welcome screen does not prompt in an interactive terminal
    Given the terminal is interactive
    When I run "tsummary"
    Then the exit code is 0
    And the output contains "tsummary help"

  Scenario: Status shows a saved token as set without revealing it
    Given the saved GitHub token is "fake-gh-999"
    When I run "tsummary"
    Then the output shows "GitHub token" as "set"
    And the output does not contain "fake-gh-999"

  Scenario Outline: The welcome screen shows the current repository
    Given the config has <saved>
    When I run "tsummary"
    Then the status table shows "Current repository" as "<shown>"

    Examples:
      | saved                              | shown                   |
      | acme/web with project "Roadmap" #3 | acme/web · Roadmap (#3) |
      | acme/web with no project           | acme/web                |
      | no current repository              | not set                 |
