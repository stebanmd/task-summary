Feature: Version
  Shows which build of the tool is installed, to confirm an install or an update worked.

  Scenario Outline: Show the installed version
    When I run "tsummary <option>"
    Then the exit code is 0
    And the output is the tool version

    Examples:
      | option    |
      | --version |
      | -v        |
