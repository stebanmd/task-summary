Feature: Tokens from environment variables
  TSUMMARY_GITHUB_TOKEN and TSUMMARY_ANTHROPIC_API_KEY win over the saved tokens, so a CI job can run
  Task Summary without a config file. They are never written to the config file.

  Scenario: The GitHub token variable wins over the saved token
    Given the saved GitHub token is "fake-gh-saved"
    And TSUMMARY_GITHUB_TOKEN is "fake-gh-env"
    And the token can read "acme/web"
    When I run "tsummary config repo acme/web"
    Then the exit code is 0
    And GitHub was called with the token "fake-gh-env"
    And the saved GitHub token is "fake-gh-saved"

  Scenario: The GitHub token variable works without a saved token
    Given TSUMMARY_GITHUB_TOKEN is "fake-gh-env"
    And the token can read "acme/web"
    When I run "tsummary config repo acme/web"
    Then the exit code is 0
    And GitHub was called with the token "fake-gh-env"
    And no GitHub token is saved

  Scenario: A blank variable falls back to the saved token
    Given the saved GitHub token is "fake-gh-saved"
    And TSUMMARY_GITHUB_TOKEN is "  "
    And the token can read "acme/web"
    When I run "tsummary config repo acme/web"
    Then GitHub was called with the token "fake-gh-saved"

  Scenario: The AI token variable wins over the saved token
    Given the saved AI token is "fake-ai-saved"
    And TSUMMARY_ANTHROPIC_API_KEY is "fake-ai-env"
    And the fake Anthropic API answers "Hello from Claude"
    When I send "Say hello"
    Then the request used the model "claude-sonnet-5-5", the key "fake-ai-env" and the prompt "Say hello"

  Scenario: Status names the variable that sets a token, without revealing it
    Given the saved GitHub token is "fake-gh-saved"
    And TSUMMARY_GITHUB_TOKEN is "fake-gh-env"
    And TSUMMARY_ANTHROPIC_API_KEY is "fake-ai-env"
    When I run "tsummary status"
    Then the status table shows "GitHub token" as "set by TSUMMARY_GITHUB_TOKEN"
    And the status table shows "AI token" as "set by TSUMMARY_ANTHROPIC_API_KEY"
    And the output does not contain "fake-gh-env"
    And the output does not contain "fake-ai-env"
