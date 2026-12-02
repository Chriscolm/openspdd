# User Story #000: Basic Calculator Application

## User Story

As a user,  
I want to enter a calculation in the format `<operator> <number1> <number2>`,  
so that I can perform basic arithmetic operations and immediately see the result.

## Acceptance Criteria

### AC1 - Console Application

The application shall be implemented as a console application.

### AC2 - Input Format

The application shall accept user input in the following format:

```text
<operator> <number1> <number2>
```

### AC3 - Supported Operations

The following operations shall be supported:

| Operation | Long Command | Short Command |
|------------|-------------|--------------|
| Addition | `add` | `a` |
| Subtraction | `subtract` | `s` |
| Multiplication | `multiply` | `m` |
| Division | `divide` | `d` |

### AC4 - Example Inputs

```text
add 1 1
a 1 1

subtract 5 2
s 5 2

multiply 2 6
m 2 6

divide 45 9
d 45 9
```

### AC5 - Result Output

After a successful calculation, the application shall display the result in the following format:

```text
The result is [value]
```

Example:

```text
The result is 2
```

### AC6 - Continuous Operation

After displaying the result, the application shall remain running and wait for the next user input.

### AC7 - Application Exit

The application shall terminate when the user enters one of the following commands:

```text
q
```

or

```text
quit
```

## Notes

- Error handling is out of scope.
- Validation of the input format is out of scope.
- Handling division by zero is out of scope.
- These topics shall be covered by separate user stories.
- This story focuses on the happy path and continuous command processing.