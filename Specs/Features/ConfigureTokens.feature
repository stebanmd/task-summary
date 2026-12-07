Feature: Configure tokens
  Tokens are saved per user, outside the repository, and never shown back.

  Scenario: Save the GitHub token passed as an argument
    When I run "tsummary config gh-token fake-gh-111"
    Then the exit code is 0
    And the saved GitHub token is "fake-gh-111"
    And the output contains "GitHub token saved"
    And the output does not contain "fake-gh-111"

  Scenario: Save the AI token typed at a hidden prompt
    Given the terminal is interactive
    And I will type "fake-ai-222"
    When I run "tsummary config ai-token"
    Then the exit code is 0
    And the saved AI token is "fake-ai-222"
    And the output does not contain "fake-ai-222"
    And the output contains "Press Ctrl+C to cancel and keep the saved token"

  Scenario: Surrounding whitespace is trimmed
    When I run tsummary with arguments "config", "gh-token", "  fake-gh-333 "
    Then the saved GitHub token is "fake-gh-333"

  Scenario: An empty token is rejected
    When I run tsummary with arguments "config", "gh-token", "   "
    Then the exit code is 1
    And the output contains "cannot be empty"
    And no GitHub token is saved

  Scenario: Saving one token keeps the other
    Given the saved AI token is "fake-ai-keep"
    When I run "tsummary config gh-token fake-gh-new"
    Then the saved AI token is "fake-ai-keep"

  Scenario: A config file that is not valid JSON is reported, not overwritten
    Given the config file contains "{ not json"
    When I run "tsummary config gh-token fake-gh-111"
    Then the exit code is 1
    And the output contains "config.json"
    And the config file still contains "{ not json"

  @unix
  Scenario: The config file is readable only by its owner
    Given the config file exists with mode 644
    When I run "tsummary config gh-token fake-gh-111"
    Then the config file mode is 600
    And the config folder mode is 700

  Scenario: Save the GitHub token piped from another command
    Given "fake-gh-piped" is piped into tsummary
    When I run "tsummary config gh-token"
    Then the exit code is 0
    And the saved GitHub token is "fake-gh-piped"
    And the output does not contain "fake-gh-piped"
    And the output does not contain "Ctrl+C"

  Scenario: A mistyped command does not show the token
    When I run "tsummary config gh-tokn fake-gh-typo"
    Then the exit code is 1
    And the output contains "gh-tokn"
    And the output does not contain "fake-gh-typo"

  @unix
  Scenario: A relative XDG_CONFIG_HOME is ignored
    Given XDG_CONFIG_HOME is "relative/config"
    Then tokens are saved under "~/.config/task-summary"
