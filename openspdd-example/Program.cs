using System.Globalization;

while (true)
{
    var input = Console.ReadLine();

    if (input?.Trim() is "q" or "quit")
    {
        break;
    }

    var command = ParseCommand(input!);
    var result = Calculate(command);
    Console.WriteLine($"The result is {result.ToString(CultureInfo.InvariantCulture)}");
}

CalculationCommand ParseCommand(string input)
{
    var tokens = input.Split(' ');

    var operation = tokens[0] switch
    {
        "add" or "a" => Operation.Add,
        "subtract" or "s" => Operation.Subtract,
        "multiply" or "m" => Operation.Multiply,
        "divide" or "d" => Operation.Divide,
    };

    var operand1 = double.Parse(tokens[1], CultureInfo.InvariantCulture);
    var operand2 = double.Parse(tokens[2], CultureInfo.InvariantCulture);

    return new CalculationCommand(operation, operand1, operand2);
}

double Calculate(CalculationCommand command) => command.Operation switch
{
    Operation.Add => command.Operand1 + command.Operand2,
    Operation.Subtract => command.Operand1 - command.Operand2,
    Operation.Multiply => command.Operand1 * command.Operand2,
    Operation.Divide => command.Operand1 / command.Operand2,
};

enum Operation
{
    Add,
    Subtract,
    Multiply,
    Divide,
}

record CalculationCommand(Operation Operation, double Operand1, double Operand2);
