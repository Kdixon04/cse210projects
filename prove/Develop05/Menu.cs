class Menu
{
    public int DisplayMenu()
    {
        Console.WriteLine("\n1. Create new goal");
        Console.WriteLine("2. List goals");
        Console.WriteLine("3. Save goals");
        Console.WriteLine("4. Load goals");
        Console.WriteLine("5. Record event");
        Console.WriteLine("6. Quit");

        return ReadChoice("Select a choice: ", 1, 6);
    }

    public int DisplayCreateGoalMenu()
    {
        Console.WriteLine("\n1. Simple goal");
        Console.WriteLine("2. Eternal goal");
        Console.WriteLine("3. Checklist goal");

        return ReadChoice("Select a goal type: ", 1, 3);
    }

    private static int ReadChoice(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine("Invalid choice.");
        }
    }
}
