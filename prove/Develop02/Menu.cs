class Menu
{
    public int ProcessMenu()
    {
        while (true)
        {
            Console.WriteLine("\nWelcome to the Journal Program.");
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Write a new entry");
            Console.WriteLine("2. Display the journal");
            Console.WriteLine("3. Save the journal to a file");
            Console.WriteLine("4. Load the journal from a file");
            Console.WriteLine("5. Quit");
            Console.Write("> ");

            if (int.TryParse(Console.ReadLine(), out int input) && input >= 1 && input <= 5)
            {
                return input;
            }

            Console.WriteLine("Please enter a number from 1 to 5.");
        }
    }
}
