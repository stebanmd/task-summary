Feature: Configure Claude
  The Claude model, effort and max tokens are saved in the per-user config file.
  A TSUMMARY_CLAUDE_* environment variable wins over the saved value, which wins over the built-in default.

  Scenario: Built-in defaults when nothing is saved
    When I run "tsummary status"
    Then the status table shows "Claude model" as "claude-sonnet-5-5 (default)"
    And the status table shows "Claude effort" as "high (default)"
    And the status table shows "Claude max tokens" as "16000 (default)"

  Scenario Outline: Save a Claude setting
    When I run "tsummary config <command> <value>"
    Then the exit code is 0
    And the output contains "<label> saved: <value>"
    And the saved Claude setting "<command>" is "<value>"

    Examples:
      | command    | value           | label             |
      | model      | claude-opus-5-5 | Claude model      |
      | effort     | xhigh           | Claude effort     |
      | max-tokens | 32000           | Claude max tokens |

  Scenario Outline: An invalid value is rejected and not saved
    When I run "tsummary config <command> <value>"
    Then the exit code is 1
    And the output contains "<message>"
    And no Claude setting "<command>" is saved

    Examples:
      | command    | value | message                                                    |
      | effort     | fast  | Claude effort must be one of: low, medium, high, xhigh, max. |
      | effort     | High  | Claude effort must be one of: low, medium, high, xhigh, max. |
      | max-tokens | 0     | Claude max tokens must be a positive whole number.         |
      | max-tokens | 1.5   | Claude max tokens must be a positive whole number.         |
      | max-tokens | abc   | Claude max tokens must be a positive whole number.         |

  Scenario: An empty value is rejected
    When I run tsummary with arguments "config", "model", "  "
    Then the exit code is 1
    And the output contains "cannot be empty"
    And no Claude setting "model" is saved

  Scenario: Reset a Claude setting to its default
    Given the saved Claude setting "effort" is "low"
    When I run "tsummary config effort --reset"
    Then the exit code is 0
    And the output contains "Claude effort reset to the default (high)"
    And no Claude setting "effort" is saved

  Scenario: The saved value wins over the default, the environment variable over both
    Given the saved Claude setting "model" is "claude-opus-5-5"
    And the saved Claude setting "effort" is "low"
    And TSUMMARY_CLAUDE_EFFORT is "max"
    When I run "tsummary status"
    Then the status table shows "Claude model" as "claude-opus-5-5"
    And the status table shows "Claude effort" as "max (set by TSUMMARY_CLAUDE_EFFORT)"
    And the status table shows "Claude max tokens" as "16000 (default)"

  Scenario: Requests to Claude use the configured settings
    Given the saved Claude setting "model" is "claude-opus-5-5"
    And the saved Claude setting "effort" is "low"
    And TSUMMARY_CLAUDE_MAX_TOKENS is "2000"
    And the fake Anthropic API answers "Hello from Claude"
    When I send "Say hello"
    Then the request used the model "claude-opus-5-5", the effort "low" and max tokens 2000

  Scenario: An invalid environment variable stops before calling Claude
    Given TSUMMARY_CLAUDE_EFFORT is "fast"
    And the fake Anthropic API answers "Hello from Claude"
    When I send "Say hello"
    Then the error is "Claude effort must be one of: low, medium, high, xhigh, max."
    And no request reaches the Anthropic API
