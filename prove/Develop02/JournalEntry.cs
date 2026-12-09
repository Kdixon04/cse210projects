class JournalEntry
{
    private string _date;
    private string _prompt;
    private string _response;

    private static readonly string[] Prompts =
    {
        "Who was the most interesting person I interacted with today?",
        "What was the best part of my day?",
        "How did I see the hand of the Lord in my life today?",
        "What was the strongest emotion I felt today?",
        "If I had one thing I could do over today, what would it be?",
        "What is one small goal I can work toward tomorrow?",
        "What did I learn today that I want to remember?"
    };

    public JournalEntry()
    {
        _date = string.Empty;
        _prompt = string.Empty;
        _response = string.Empty;
    }

    public JournalEntry(string date, string prompt, string response)
    {
        _date = date;
        _prompt = prompt;
        _response = response;
    }

    public void DisplayJournalEntry()
    {
        Console.WriteLine($"Date: {_date}");
        Console.WriteLine($"Prompt: {_prompt}");
        Console.WriteLine($"Response: {_response}");
    }

    public void CreateJournalEntry()
    {
        Random random = new Random();
        _date = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        _prompt = Prompts[random.Next(Prompts.Length)];
        Console.WriteLine(_prompt);
        Console.Write("> ");
        _response = Console.ReadLine() ?? string.Empty;
    }

    public string ToFileString(string separator)
    {
        return $"{_date}{separator}{_prompt}{separator}{_response}";
    }
}
