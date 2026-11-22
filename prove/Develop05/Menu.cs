class Menu
{
    public int DisplayMenu()
    { Console.WriteLine("\n1. Create new goal\n2. List goals\n3. Save goals\n4. Load goals\n5. Record event\n6. Quit"); return ReadChoice("Select a choice: ", 1, 6); }
    public int DisplayCreateGoalMenu()
    { Console.WriteLine("\n1. Simple goal\n2. Eternal goal\n3. Checklist goal"); return ReadChoice("Select a goal type: ", 1, 3); }
    private static int ReadChoice(string prompt, int min, int max)
    { while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max) return value; Console.WriteLine("Invalid choice."); } }
}
