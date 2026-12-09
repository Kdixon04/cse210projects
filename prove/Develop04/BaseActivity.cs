class BaseActivity
{
    private string _name;
    private string _description;
    private int _duration;
    private DateTime _endTime;

    protected BaseActivity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected int Duration => _duration;

    public void StartActivity()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine();
        Console.WriteLine(_description);
        Console.WriteLine();
        Console.Write("How long, in seconds, would you like for your session? ");
        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a positive number of seconds: ");
        }
        Console.WriteLine("\nGet ready...");
        RunSpinnerMessage("", 3);
        StartTimer();
    }

    protected void EndActivity()
    {
        Console.WriteLine("\nWell done!!");
        RunSpinnerMessage("", 2);
        Console.WriteLine($"You have completed the {_name} for {_duration} seconds.");
        RunSpinnerMessage("", 3);
        Console.CursorVisible = true;
    }

    protected void StartTimer() => _endTime = DateTime.Now.AddSeconds(_duration);
    protected bool HasTimerExpired() => DateTime.Now >= _endTime;
    protected int SecondsRemaining() => Math.Max(0, (int)Math.Ceiling((_endTime - DateTime.Now).TotalSeconds));

    protected void RunCountDownMessage(string message, int seconds)
    {
        Console.CursorVisible = false;
        for (int i = seconds; i > 0 && !HasTimerExpired(); i--)
        {
            Console.Write($"\r{message} {i}   ");
            Thread.Sleep(1000);
        }
        Console.WriteLine();
        Console.CursorVisible = true;
    }

    protected void RunSpinnerMessage(string message, int seconds)
    {
        Console.CursorVisible = false;
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        string[] spinner = { "|", "/", "-", "\\" };
        int index = 0;
        while (DateTime.Now < endTime)
        {
            Console.Write($"\r{message} {spinner[index++ % spinner.Length]}");
            Thread.Sleep(250);
        }
        Console.Write("\r             \r");
        Console.CursorVisible = true;
    }
}
