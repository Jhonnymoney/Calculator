using Spectre.Console;
public class CalculatorView
{
    public int CalcChoice()
    {
        
        AnsiConsole.MarkupLine("");
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .AddChoices(new[] {
                "Add","Substract","Multiply", "Divide", "Exit"
            }));
        return choice switch
        {
            "Add" => 1,
            "Subtract" => 2,
            "Multiply" => 3,
            "Divide" => 4,
            "Exit" => 0,
            _ => 0
        };
    }
}