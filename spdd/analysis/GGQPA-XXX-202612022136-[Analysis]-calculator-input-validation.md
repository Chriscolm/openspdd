# SPDD Analysis: Calculator Input Validation

## Original Business Requirement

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

## Domain Concept Identification

#### Existing Concepts (from codebase / prior SPDD analysis)

- **Calculation Command, Operator/Operation, Operand, Calculation Result, Input Loop/Session, Exit Command**: all defined by the story #000 analysis (`spdd/analysis/GGQPA-XXX-202612022121-[Analysis]-basic-calculator-happy-path.md`). No code implements these yet — the project remains a greenfield console app with only `Program.cs` as a structural hook. This story operates specifically on the "parse a line into Operator + Operands" seam that the story #000 analysis explicitly recommended keeping separate, precisely so that validation like this could be inserted later without restructuring the rest of the loop.

#### New Concepts Required

- **Validation Rejection (Invalid Command Feedback)**: a response produced when a Calculation Command cannot be understood — informs the user what was wrong, produces no Calculation Result, and does not end the Input Loop/Session.
- **Invalid Command Category**: the specific, mutually exclusive reason a command was rejected — Unknown Operator, Wrong Operand Count (too few or too many), Non-Numeric Operand, or Empty Input. Each category drives a distinct message (per AC1–AC5).

#### Key Business Rules

- Only the four operators already defined by story #000 (`add`/`a`, `subtract`/`s`, `multiply`/`m`, `divide`/`d`) are valid — anything else is an Unknown Operator rejection.
- A Calculation Command must resolve to exactly two numeric Operands — fewer or more is a Wrong Operand Count rejection.
- Both Operands must be parseable as numbers — otherwise a Non-Numeric Operand rejection.
- Empty input is rejected but is explicitly **not** treated as the Exit Command — it must not terminate the Input Loop/Session.
- Every Validation Rejection must preserve the Input Loop/Session's continuous-operation guarantee — the same lifecycle rule story #000 established for successful calculations now applies to the failure path too.

## Strategic Approach

#### Solution Direction

Insert a validation step between "read the input line" and "dispatch to Operation" — the exact seam the story #000 analysis called out as something to keep clearly separated for this reason. On any validation failure, the application prints the matching Validation Rejection message and continues the Input Loop/Session without ever reaching the Operation-dispatch logic.

#### Key Design Decisions

- **Validation ordering**: check sequentially — tokenize the input, then operand count, then operator membership, then numeric parseability — versus performing all checks in one undifferentiated pass. → **Recommendation**: sequential, ordered checks, since each AC (1–5) describes a distinct, specific rejection message, and a sequential approach naturally produces the correct message for the first problem found. The exact order when multiple problems coexist is not specified by the ACs (see Risk & Gap Analysis below) and should be treated as an implementation choice, not a business rule.
- **Empty-input handling**: treat empty input as its own explicit first check before any tokenizing, rather than letting it fall through generic tokenization/splitting logic. → **Recommendation**: check for empty/whitespace-only input first; this avoids inconsistent behavior across different string-splitting approaches and directly satisfies AC5's requirement that empty input must not be mistaken for the Exit Command.
- **Rejection mechanism**: explicit guard-clause-style validation (check conditions, print a message, continue the loop) versus exception-based control flow (attempt to parse, catch failures). → **Recommendation**: explicit guard clauses. Malformed input is an expected, routine case for this story — not an exceptional circumstance — so using exceptions as the primary control-flow mechanism is a poor conceptual fit, independent of any specific language/exception-handling implementation detail.

#### Alternatives Considered

- **Exception-driven validation** (parse first, catch failures, derive the message from the exception type): rejected because invalid input here is an expected, everyday scenario for this story, not an exceptional one — treating it as an exception blurs the distinction between "things that can normally happen" and "things that shouldn't happen."
- **Single generic rejection message** for all invalid-input cases: rejected because AC1–AC4 each describe distinctly different message content (unrecognized operator vs. wrong count vs. non-numeric value), so a generic message would under-deliver on the story's own acceptance criteria.

## Risk & Gap Analysis

#### Requirement Ambiguities

- **Check ordering when multiple problems coexist**: e.g. `xyz one two` has both an unknown operator and non-numeric operands — the ACs don't specify which rejection message should win. Needs either clarification or a documented default (this analysis assumes operator-membership is checked before operand-numeric-ness, as a reasonable default, but this should be confirmed).
- **Case sensitivity of operator matching**: not addressed by this story either — consistent with story #000's analysis, this remains an open assumption that happy-path/validated input is expected in exact lowercase.
- **Whether negative or decimal operands count as "numeric"**: this story's ACs only show non-numeric *words* (`one`, `two`) as the rejection example, not negative numbers or decimals. Consistent with story #000's analysis recommending a floating-point numeric type, this analysis assumes negative and decimal values are valid numeric Operands and should NOT be rejected by this story's validation — but this is an assumption carried over from story #000, not something story 001's own ACs confirm directly.

#### Edge Cases

- **Extra or irregular whitespace between tokens** (e.g. `add  1   1`): depending on the tokenization approach, this could be mis-categorized as a Wrong Operand Count rejection even though the user's intent was a valid two-operand command. Not covered by any AC — flagged as a behavioral risk to resolve during detailed design.
- **Leading/trailing whitespace around the whole line**: similarly not addressed by any AC.
- **Mixed case or partial-match operator strings** (e.g. `Add`, `ad`): not addressed; falls under the case-sensitivity ambiguity above.

#### Technical Risks

- No concurrency, performance, or data-integrity concerns — this is pure string-parsing logic layered onto an existing single-threaded console loop.
- The main risk is behavioral rather than technical: a tokenization choice that doesn't account for whitespace edge cases could cause AC6 ("valid commands still work") to intermittently fail for otherwise-valid input with unusual spacing.

#### Acceptance Criteria Coverage

| AC# | Description | Addressable? | Gaps/Notes |
|-----|-------------|--------------|------------|
| AC1 | Unknown operator is rejected | Yes | Addressed by the operator-membership check in the proposed sequential validation. |
| AC2 | Too few numbers is rejected | Yes | Addressed by the operand-count check. |
| AC3 | Too many numbers is rejected | Yes | Addressed by the same operand-count check as AC2. |
| AC4 | Non-numeric value is rejected | Yes | Addressed by the numeric-parseability check; exact wording of "which value is wrong" is an implementation detail. |
| AC5 | Empty input is rejected without exiting | Yes | Addressed by the recommended "check empty input first" step; depends on this check happening *before* the Exit Command check, or being clearly distinguished from it. |
| AC6 | Valid commands still work after an invalid one | Yes | Addressed as a natural consequence of the Input Loop/Session continuing after any Validation Rejection — no special-case logic needed beyond ensuring the loop doesn't terminate or retain state from the prior rejected command. |

All six ACs are addressable within this story's scope using the proposed approach; no coverage gaps were found. Division-by-zero handling remains intentionally out of scope here, as it is covered by `user-story-002-calculator-division-by-zero-handling.md`.
