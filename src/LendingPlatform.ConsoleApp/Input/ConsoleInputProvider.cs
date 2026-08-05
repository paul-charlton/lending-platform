namespace LendingPlatform.ConsoleApp.Input;

/// <summary>
/// Reads and validates raw console input, re-prompting with a warning until a valid
/// value is entered. Kept separate from Program.cs so the presentation-layer
/// "how do we talk to the terminal" concern doesn't get mixed in with the
/// orchestration flow (SRP).
/// </summary>
public static class ConsoleInputProvider
{
    public static decimal ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine();

            if (decimal.TryParse(raw, out var value) && value > 0)
                return value;

            Console.WriteLine("  Warning: please enter a valid positive number.");
        }
    }

    public static int ReadCreditScore(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine();

            if (int.TryParse(raw, out var value) && value is >= 1 and <= 999)
                return value;

            Console.WriteLine("  Warning: please enter a whole number between 1 and 999.");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine()?.Trim().ToLowerInvariant();

            switch (raw)
            {
                case "y" or "yes":
                    return true;
                case "n" or "no":
                    return false;
                default:
                    Console.WriteLine("  Warning: please answer 'y' or 'n'.");
                    break;
            }
        }
    }
}
