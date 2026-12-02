# User Story #1: Calculator Input Validation

## User Story

As a user,
I want the calculator to reject commands it doesn't understand instead of crashing,
so that a typo or mistake doesn't end my session.

Story #0 (Basic Calculator Application) implemented the happy path assuming every command is well-formed. In practice users mistype the operator, forget a number, add an extra one, or type text where a number is expected. Without validation, any of these would crash the application, breaking the continuous-operation guarantee (AC6 of Story #0). This story adds that validation so the application degrades gracefully instead of terminating unexpectedly.

## Scope In

- Rejecting an operator that isn't one of `add`/`a`, `subtract`/`s`, `multiply`/`m`, `divide`/`d`.
- Rejecting input with fewer or more than two numbers after the operator.
- Rejecting input where one or both numbers can't be read as a number.
- Rejecting empty input (pressing Enter with nothing typed).
- In every rejection case, showing a clear message and keeping the application running for the next input.

## Scope Out

- Division by zero — covered by a separate story (#2), since that is a valid command with an undefined mathematical result, not a malformed command.
- Supporting operators beyond the four defined in Story #0.
- Locale-specific number formats (e.g. decimal commas, thousands separators).
- Logging or persisting invalid attempts.

## Acceptance Criteria

### AC1: Unknown operator is rejected

**Given** the application is running
**When** the user enters `xyz 1 1`
**Then** the application displays a message indicating that `xyz` is not a recognized operation, shows no calculation result, and continues waiting for the next input.

### AC2: Too few numbers is rejected

**Given** the application is running
**When** the user enters `add 5`
**Then** the application displays a message indicating that two numbers are required but only one was provided, shows no calculation result, and continues waiting for the next input.

### AC3: Too many numbers is rejected

**Given** the application is running
**When** the user enters `add 1 2 3`
**Then** the application displays a message indicating that two numbers are required but three were provided, shows no calculation result, and continues waiting for the next input.

### AC4: Non-numeric value is rejected

**Given** the application is running
**When** the user enters `add one two`
**Then** the application displays a message indicating that `one` is not a valid number, shows no calculation result, and continues waiting for the next input.

### AC5: Empty input is rejected without exiting

**Given** the application is running
**When** the user presses Enter without typing anything
**Then** the application displays a message indicating that no command was entered, does **not** terminate the application, and continues waiting for the next input.

### AC6: Valid commands still work after an invalid one

**Given** the application is running and the user has just entered an invalid command (e.g. `xyz 1 1`)
**When** the user then enters a valid command, e.g. `add 1 1`
**Then** the application displays `The result is 2`, confirming that one rejected command does not affect subsequent valid commands.

## Notes

- Exact wording of the rejection messages is left to implementation; the business requirement is that the message clearly identifies what was wrong.
- Division by zero is explicitly out of scope here and is covered by Story #2.
