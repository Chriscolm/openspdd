# User Story #2: Division by Zero Handling

## User Story

As a user,
I want dividing by zero to give me a clear message instead of a crash or a nonsense result,
so that I can trust the calculator's output.

Story #0 (Basic Calculator Application) explicitly deferred division-by-zero handling. A command like `divide 45 0` is syntactically valid — a recognized operator with two numbers — but the result is mathematically undefined. Without explicit handling this would either crash the session or display a confusing result, undermining user trust. This story defines the expected, user-friendly behavior for that specific case.

## Scope In

- Detecting a `divide`/`d` command where the second number (the divisor) is zero.
- Rejecting that command with a clear message instead of attempting the calculation.
- Keeping the application running afterward, consistent with the continuous-operation guarantee (AC6 of Story #0).

## Scope Out

- General input validation (unknown operators, wrong operand counts, non-numeric values) — covered by Story #1.
- Zero as an operand for operations other than division (e.g. `multiply 5 0`), which is a perfectly valid calculation.
- Floating-point or near-zero edge cases.

## Acceptance Criteria

### AC1: Dividing by zero using the long command is rejected

**Given** the application is running
**When** the user enters `divide 45 0`
**Then** the application displays a message indicating that division by zero is not allowed, shows no numeric result, and continues waiting for the next input.

### AC2: Dividing by zero using the short command is rejected

**Given** the application is running
**When** the user enters `d 10 0`
**Then** the application displays the same division-by-zero message as AC1, shows no numeric result, and continues waiting for the next input.

### AC3: Zero is only special-cased for division

**Given** the application is running
**When** the user enters `multiply 5 0`
**Then** the application performs the calculation normally and displays `The result is 0`, confirming that zero as an operand is only rejected for division.

### AC4: Valid divisions still work after a rejected division by zero

**Given** the application is running and the user has just entered `divide 10 0`
**When** the user then enters `divide 45 9`
**Then** the application displays `The result is 5`, confirming that a rejected division by zero does not affect subsequent valid divisions.

## Notes

- Exact wording of the rejection message is left to implementation; the business requirement is that the message clearly identifies that division by zero is not permitted.
- This story assumes operands are already confirmed numeric per Story #1; it does not re-validate general input format.
