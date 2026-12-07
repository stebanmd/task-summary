Feature: Help
  The help text ships inside the tool, so it works from any folder.

  Scenario: Show the help document
    When I run "tsummary help"
    Then the exit code is 0
    And the output contains "tsummary config gh-token"
    And the output contains "tsummary config ai-token"
    And the output contains "tsummary status"

  Scenario: The usage line shows the command to type
    When I run "tsummary --help"
    Then the output contains "tsummary ["

  Scenario: Help shows the repository command
    When I run "tsummary help"
    Then the output contains "tsummary config repo"
    And the output contains "--project"
