using System;

class Program
{
    static void Main(string[] args)
    {
        // Creativity: the program hides only words that are still visible, so every
        // press of Enter makes progress until the entire scripture is hidden.
        Scripture scripture = new Scripture(
            "Proverbs", 3, 5, 6,
            "Trust in the Lord with all thine heart and lean not unto thine own understanding. " +
            "In all thy ways acknowledge him and he shall direct thy paths.");

        while (true)
        {
            Console.Clear();
            scripture.Display();

            if (scripture.IsCompletelyHidden())
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Press Enter to hide words or type quit: ");
            string input = Console.ReadLine() ?? "quit";

            if (input.Trim().Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            scripture.HideRandomWords(3);
        }
    }
}
