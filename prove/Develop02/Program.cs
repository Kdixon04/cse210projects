class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        Journal journal = new Journal();
        int response;

        do
        {
            response = menu.ProcessMenu();
            switch (response)
            {
                case 1:
                    journal.CreateEntry();
                    break;
                case 2:
                    journal.DisplayJournal();
                    break;
                case 3:
                    journal.WriteToFile(ObtainFileName("What is the filename to save the journal to?"));
                    break;
                case 4:
                    journal.ReadFromFile(ObtainFileName("What is the filename to load the journal from?"));
                    break;
                case 5:
                    Console.WriteLine("Thank you for using the Journal Program.");
                    break;
            }
        } while (response != 5);
    }

    private static string ObtainFileName(string prompt)
    {
        Console.WriteLine(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    // Creativity beyond the core requirements: invalid choices, empty journals,
    // missing files, and save/load errors are handled without crashing the program.
}
