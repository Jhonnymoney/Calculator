namespace OpgCalculator;
using Spectre.Console;
class Program
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        CalculatorView calculatorView = new CalculatorView();

        var choice = calculatorView.CalcChoice();
        
        if (choice == 0)
            return;

        (double a, double b)? values = GetUserInput();
        if (values == null)
        {
            Console.WriteLine("Invalid value");
            return;
        }

        double a = values!.Value.a;
        double b = values!.Value.b;

        
        if (choice == 0) //Exits
            return;

        switch (choice) //Does the action based on the choice
        {
            case 1:
                Console.WriteLine($"{a} + {b} = " + calculator.Add(a, b));
                break;
            case 2:
                Console.WriteLine($"{a} - {b} = " + calculator.Subtract(a, b));
                break;
            case 3:
                Console.WriteLine($"{a} * {b} = " + calculator.Multiply(a, b));
                break;
            case 4:
                Console.WriteLine($"{a} / {b} = " + calculator.Divide(a, b));
                break;
            case 0: //exits the program
                return;
        }
        (double, double)? GetUserInput()
        {
            Console.WriteLine("Enter the numbers: (example: 1, 2) ");
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
                return null;

            string[] inputs = input.Trim().Split(", "); //will make it so you have to add (, ) to seperate the numbers

            if (inputs.Length != 2)
                return null;

            bool validA = double.TryParse(inputs[0].Trim(), out double a);// [0]=first number
            bool validB = double.TryParse(inputs[1].Trim(), out double b);// [1]=second number
            if (!validA || !validB)
                return null;
            return (a, b);
        }
    }
}

