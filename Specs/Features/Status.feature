Feature: Status
  tsummary status shows what is configured, the same table as the welcome screen.

  Scenario: Status with nothing configured
    When I run "tsummary status"
    Then the exit code is 0
    And the status table shows "GitHub token" as "not set"
    And the status table shows "AI token" as "not set"
    And the status table shows "Current repository" as "not set"

  Scenario: Status shows everything configured without revealing the tokens
    Given the saved GitHub token is "fake-gh-999"
    And the saved AI token is "fake-ai-999"
    And the config has acme/web with project "Roadmap" #3
    When I run "tsummary status"
    Then the exit code is 0
    And the status table shows "GitHub token" as "set"
    And the status table shows "AI token" as "set"
    And the status table shows "Current repository" as "acme/web · Roadmap (#3)"
    And the output does not contain "fake-gh-999"
    And the output does not contain "fake-ai-999"
