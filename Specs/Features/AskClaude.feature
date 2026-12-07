Feature: Ask Claude
  The Claude client sends a prompt with the saved AI token and returns Claude's text reply.

  Scenario: A prompt gets Claude's plain reply
    Given the saved AI token is "fake-ai-123"
    And the fake Anthropic API answers "Hello from Claude"
    When I send "Say hello"
    Then the reply is "Hello from Claude"
    And the request used the model "claude-sonnet-5-5", the key "fake-ai-123" and the prompt "Say hello"

  Scenario: Several text blocks are joined into one reply
    Given the saved AI token is "fake-ai-123"
    And the fake Anthropic API answers with two text blocks, "Part one. " and "Part two."
    When I send "Say hello"
    Then the reply is "Part one. Part two."

  Scenario: No saved token stops before calling Claude
    Given no AI token is saved
    When I send "Say hello"
    Then the error is "AI token not set. Run tsummary config ai-token."
    And no request reaches the Anthropic API

  Scenario: A rejected token is reported without showing it
    Given the saved AI token is "fake-ai-bad"
    And the fake Anthropic API answers 401
    When I send "Say hello"
    Then the error is "Invalid AI token."
    And the error does not contain "fake-ai-bad"

  Scenario Outline: Claude stays unavailable
    Given the fake Anthropic API answers <status> on every attempt
    When I send "Say hello"
    Then the error is "Claude is unavailable right now. Try again later."

    Examples:
      | status |
      | 429    |
      | 529    |
      | 500    |
      | 503    |

  Scenario: The server-side fallback is requested
    Given the fake Anthropic API answers "Hello from Claude"
    When I send "Say hello"
    Then the request asked for the server-side fallback "default"
