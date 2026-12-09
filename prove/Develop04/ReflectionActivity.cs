class ReflectionActivity : BaseActivity
{
    private readonly List<FlaggedString> _prompts = new();
    private readonly List<FlaggedString> _questions = new();
    private readonly Random _random = new();

    public ReflectionActivity()
        : base("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.") => SetPromptsAndQuestions();

    public void RunActivity()
    {
        StartActivity();
        FlaggedString prompt = ChooseUnused(_prompts);
        Console.WriteLine($"\nConsider the following prompt:\n> {prompt.Text}");
        RunSpinnerMessage("", Math.Min(5, SecondsRemaining()));
        while (!HasTimerExpired())
        {
            FlaggedString question = ChooseUnused(_questions);
            Console.WriteLine($"\n{question.Text}");
            RunSpinnerMessage("", Math.Min(5, SecondsRemaining()));
        }
        EndActivity();
    }

    public void SetPromptsAndQuestions()
    {
        _prompts.AddRange(new[]
        {
            new FlaggedString("Think of a time when you stood up for someone else."),
            new FlaggedString("Think of a time when you did something really difficult."),
            new FlaggedString("Think of a time when you helped someone in need."),
            new FlaggedString("Think of a time when you did something truly selfless.")
        });
        string[] questions =
        {
            "Why was this experience meaningful to you?", "Have you ever done anything like this before?", "How did you get started?", "How did you feel when it was complete?", "What made this time different than other times when you were not as successful?", "What is your favorite thing about this experience?", "What could you learn from this experience that applies to other situations?", "What did you learn about yourself through this experience?", "How can you keep this experience in mind in the future?"
        };
        _questions.AddRange(questions.Select(question => new FlaggedString(question)));
    }

    public void ResetPromptsUsage()
    {
        foreach (FlaggedString item in _prompts.Concat(_questions)) item.Reset();
    }

    private FlaggedString ChooseUnused(List<FlaggedString> items)
    {
        List<FlaggedString> available = items.Where(item => !item.HasBeenUsed).ToList();
        if (available.Count == 0)
        {
            foreach (FlaggedString item in items) item.Reset();
            available = items;
        }
        FlaggedString selected = available[_random.Next(available.Count)];
        selected.MarkAsUsed();
        return selected;
    }
}
