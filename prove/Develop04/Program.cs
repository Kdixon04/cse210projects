class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Mindfulness Activities\n\nMenu Options:");
            Console.WriteLine("  1. Start breathing activity\n  2. Start reflection activity\n  3. Start listing activity\n  4. Quit");
            Console.Write("Select a choice from the menu: ");
            switch (Console.ReadLine())
            {
                case "1": new BreathingActivity().RunActivity(); break;
                case "2": new ReflectionActivity().RunActivity(); break;
                case "3": new ListingActivity().RunActivity(); break;
                case "4": return;
                default: Console.WriteLine("Please enter a number from 1 to 4."); Thread.Sleep(1500); break;
            }
        }
    }
}
