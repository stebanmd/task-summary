Feature: Welcome
  Running tsummary without arguments greets the user, shows what is configured
  and, in an interactive terminal, offers a menu to configure it.

  Scenario: Welcome with nothing configured, non-interactive terminal
    When I run "tsummary"
    Then the exit code is 0
    And the output contains "Welcome to Task Summary"
    And the output shows "GitHub token" as "not set"
    And the output shows "AI token" as "not set"
    And the output contains "tsummary help"

  Scenario: Status shows a saved token as set without revealing it
    Given the saved GitHub token is "fake-gh-999"
    When I run "tsummary"
    Then the output shows "GitHub token" as "set"
    And the output does not contain "fake-gh-999"

  Scenario: Set the GitHub token from the menu
    Given the terminal is interactive
    And I will choose "Set GitHub token" from the menu
    And I will type "fake-gh-menu"
    And I will choose "Exit" from the menu
    When I run "tsummary"
    Then the exit code is 0
    And the saved GitHub token is "fake-gh-menu"
    And the output does not contain "fake-gh-menu"

  Scenario: Show help from the menu
    Given the terminal is interactive
    And I will choose "Show help" from the menu
    And I will choose "Exit" from the menu
    When I run "tsummary"
    Then the output contains "tsummary config gh-token"

  Scenario Outline: The welcome screen shows the current repository
    Given the config has <saved>
    When I run "tsummary"
    Then the status table shows "Current repository" as "<shown>"

    Examples:
      | saved                              | shown                   |
      | acme/web with project "Roadmap" #3 | acme/web · Roadmap (#3) |
      | acme/web with no project           | acme/web                |
      | no current repository              | not set                 |
