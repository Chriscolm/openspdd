# Basic Calculator Console Application

## Requirements

Implement a continuously running console calculator that parses a single-line `<operator> <number1> <number2>` command, performs one of four arithmetic operations (addition, subtraction, multiplication, division), and immediately prints the result, repeating until the user explicitly exits the session.

## Entities

```mermaid
classDiagram
direction TB

class Operation {
    <<enumeration>>
    Add
    Subtract
    Multiply
    Divide
}

class CalculationCommand {
    +Operation Operation
    +double Operand1
    +double Operand2
}

CalculationCommand --> Operation : uses
```

## Approach

1. Solution Structure:
   - Single-file console loop implemented directly in `Program.cs`, using top-level statements consistent with the existing project template.
   - One function parses raw console input into a `CalculationCommand`; a second function dispatches that command to a computed `double` result via a switch expression.
   - No additional projects, classes, interfaces, or layers are introduced — the structure stays proportionate to a 4-operation, single-session console utility.

2. Technical Implementation:
   - Use plain `Console.ReadLine()` / `Console.WriteLine()` for all I/O; no external libraries or NuGet packages are required.
   - Represent both operands and the computed result as `double` (not an integer type), so that non-exact divisions (e.g. `divide 7 2`) render a correct fractional result instead of being silently truncated.
   - No dependency injection container, no web framework, and no global exception-handling infrastructure — none of this is proportionate to a single-file console script with four fixed operations.

3. Business Logic:
   - Loop indefinitely: read a line of input.
   - Check the trimmed input against the exit sentinels `q` and `quit` (exact, case-sensitive match) first; if matched, end the loop and the program.
   - Otherwise, split the input into exactly three whitespace-separated tokens (this story assumes well-formed input — malformed input handling is explicitly out of scope and owned by a separate story).
   - Map the first token to an `Operation` value, supporting both the long alias (`add`, `subtract`, `multiply`, `divide`) and the short alias (`a`, `s`, `m`, `d`) for each operation.
   - Parse the second and third tokens as `double` operands.
   - Compute the result for the resolved `Operation` and the two operands.
   - Print the result as `The result is {result}` and continue the loop.

## Structure

### Inheritance Relationships

1. `Operation` is a plain enum with four fixed members (`Add`, `Subtract`, `Multiply`, `Divide`) — no inheritance hierarchy is needed or appropriate for a fixed set of four operations.
2. `CalculationCommand` is a plain C# `record` with no base type beyond the implicit `record` equality/immutability behavior.

### Dependencies

1. The `Main` loop (top-level statements in `Program.cs`) depends on a `ParseCommand` function and a `Calculate` function, both defined as local functions within the same file.
2. `ParseCommand` produces a `CalculationCommand`; `Calculate` consumes a `CalculationCommand` and produces a `double`. Neither function depends on any class, service, or external component.

### Layered Architecture

This console application intentionally has **no** Controller/Service/Repository layering — that architecture is not justified by a single-file, four-operation console loop. Instead:

1. Input Layer: `Console.ReadLine()` call at the top of each loop iteration.
2. Parsing/Dispatch Layer: `ParseCommand` converts raw input into a `CalculationCommand`; `Calculate` converts a `CalculationCommand` into a `double` result.
3. Output Layer: a single `Console.WriteLine` call per successful iteration, formatting the result with `CultureInfo.InvariantCulture` so output is identical regardless of the host machine's locale.

## Operations

### Create Enum - Operation

1. Responsibility: represents the four supported arithmetic operations.
2. Values: `Add`, `Subtract`, `Multiply`, `Divide`.
3. Constraints: exactly these four values; no additional operations are added in this story.

### Create Record - CalculationCommand

1. Responsibility: represents a single, successfully parsed user command, ready to be computed.
2. Attributes:
   - `Operation`: `Operation` - the resolved operation to perform.
   - `Operand1`: `double` - the first numeric value.
   - `Operand2`: `double` - the second numeric value.
3. Constraints: immutable (declared as a C# `record`); only constructed after the input has been successfully parsed — never partially populated.

### Implement Method - ParseCommand(string input): CalculationCommand

1. Interface Definition: a local function in `Program.cs` that converts a raw input line into a `CalculationCommand`.
2. Core Method Logic:
   - Split `input` on whitespace into tokens.
   - Map the first token to an `Operation` using a switch expression: `"add"` or `"a"` → `Operation.Add`; `"subtract"` or `"s"` → `Operation.Subtract`; `"multiply"` or `"m"` → `Operation.Multiply`; `"divide"` or `"d"` → `Operation.Divide`.
   - Parse the second token as `double` using `CultureInfo.InvariantCulture` → `Operand1`.
   - Parse the third token as `double` using `CultureInfo.InvariantCulture` → `Operand2`.
   - Construct and return a `CalculationCommand` from the resolved operation and the two parsed operands.
3. Input Validation: intentionally none. This story's scope assumes well-formed input only; no guard clauses, no try/catch, no fallback behavior for unrecognized operators or non-numeric tokens.
4. Note for future stories: this function is kept as a single, clearly separated parsing step specifically so a later input-validation story can insert checks here without restructuring the rest of the program.

### Implement Method - Calculate(CalculationCommand command): double

1. Interface Definition: a local function in `Program.cs` that computes the result of a `CalculationCommand`.
2. Core Method Logic: a switch expression over `command.Operation`:
   - `Operation.Add` → `command.Operand1 + command.Operand2`
   - `Operation.Subtract` → `command.Operand1 - command.Operand2`
   - `Operation.Multiply` → `command.Operand1 * command.Operand2`
   - `Operation.Divide` → `command.Operand1 / command.Operand2`
3. Exception Handling: intentionally none. Division by a zero divisor is not special-cased in this story (standard `double` division by zero produces `Infinity`/`NaN` rather than throwing); a dedicated, user-facing rejection for that case is explicitly out of scope here and owned by a separate story.
4. Return Value: the computed `double` result, unrounded and unformatted beyond default `double` string conversion.

### Implement Main Loop - Program (top-level statements)

1. Responsibility: drive the continuous read-evaluate-print cycle for the entire application lifetime.
2. Core Logic:
   - Loop indefinitely:
     - Read a line via `Console.ReadLine()`.
     - If the trimmed input equals `"q"` or `"quit"` (exact, case-sensitive match), exit the loop and end the program.
     - Otherwise, call `ParseCommand(input)`, then `Calculate(command)`, then print `Console.WriteLine($"The result is {result.ToString(CultureInfo.InvariantCulture)}")`.
     - Continue looping after every successful calculation.
3. Constraints: no output is printed other than the result line (and nothing at all on exit) — the requirement specifies no prompt text.

## Norms

1. Language Style: use C# top-level statements in `Program.cs`, consistent with the existing project template; prefer switch expressions over if/else chains for operator and operation dispatch, consistent with idiomatic modern C#.
2. Naming: PascalCase for types and methods/local functions (`Operation`, `CalculationCommand`, `ParseCommand`, `Calculate`); camelCase for local variables and parameters.
3. Numeric Handling: operands and the computed result are `double` throughout the implementation — never `int` or `decimal` — so that non-exact division renders correctly.
4. Output Formatting: interpolate the result into the fixed string `"The result is {value}"`, formatting the `double` with `CultureInfo.InvariantCulture` so the decimal separator is always `.` regardless of the host machine's locale (default `double.ToString()` is culture-dependent and would otherwise render e.g. `3,5` on non-US locales); do not introduce rounding or any other formatting beyond this.
5. Scope Discipline: do not add input validation, guard clauses, try/catch blocks, or division-by-zero special-casing in this story's code. Keep `ParseCommand` and `Calculate` as clearly separate, single-purpose steps so that future stories can extend each independently without restructuring this implementation.
6. No Framework Infrastructure: do not introduce ASP.NET-style controllers, services, dependency injection containers, or a global exception handler — none of this is proportionate to a single-file console utility with four fixed operations.
7. Documentation: no XML doc comments or other documentation are required for this story's small set of local functions; names should be self-explanatory.

## Safeguards

1. Functional Constraints: exactly four operations are recognized — `add`/`a`, `subtract`/`s`, `multiply`/`m`, `divide`/`d` — via exactly the aliases specified in the requirement; no other operator strings are treated as valid in this story's implementation.
2. Performance Constraints: each command must be parsed and computed synchronously within a single loop iteration with no perceptible delay; given the application performs only in-memory arithmetic with no I/O beyond the console, no specific latency budget needs to be measured or enforced.
3. Security Constraints: not applicable — the application has no network exposure, no persistence, and no input source other than local console stdin.
4. Integration Constraints: not applicable — the project has zero NuGet package references and no external service dependencies; this story must not introduce any.
5. Business Rule Constraints: output must exactly match the format `The result is [value]` after every successful calculation; the application must continue running and accept further input after every successful calculation; the application must terminate if and only if the user enters exactly `q` or `quit`.
6. Exception Handling Constraints: not applicable for this story — no custom exception types, no exception handlers, and no defensive/guard code should be introduced; malformed input and division-by-zero are explicitly out of scope and are owned by separate follow-up stories.
7. Technical Constraints: the `TargetFramework` value `net11.0` currently present in `openspdd-example.csproj` is almost certainly incorrect, since no public .NET 11 release exists — this should be verified and corrected to a valid, installed .NET SDK version before this implementation is built.
8. Data Constraints: operands and the computed result must be represented as `double`, not an integer type, so that non-exact division (e.g. `divide 7 2`) produces a correct fractional result rather than a silently truncated one.
9. API Constraints: not applicable — this is a console application with no HTTP or other API surface.
