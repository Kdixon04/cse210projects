class ListingActivity : BaseActivity
{
    private readonly List<FlaggedString> _prompts = new();
    private readonly Random _random = new();

    public ListingActivity()
        : base("Listing Activity", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.") => SetPrompts();

    public void RunActivity()
    {
        StartActivity();
        FlaggedString prompt = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine($"\nList as many responses as you can to this prompt:\n> {prompt.Text}");
        Console.WriteLine("You may begin in:");
        RunCountDownMessage("", Math.Min(5, Duration));
        int count = 0;
        while (!HasTimerExpired())
        {
            Console.Write(" ");
            Console.ReadLine();
            count++;
        }
        Console.WriteLine($"\nYou listed {count} items.");
        EndActivity();
    }

    public void SetPrompts() => _prompts.AddRange(new[]
    {
        new FlaggedString("Who are people that you appreciate?"), new FlaggedString("What are personal strengths of yours?"), new FlaggedString("Who are people that you have helped this week?"), new FlaggedString("When have you felt the Holy Ghost this month?"), new FlaggedString("Who are some of your personal heroes?")
    });

    public void ResetPromptsUsage()
    {
        foreach (FlaggedString prompt in _prompts) prompt.Reset();
    }
}
