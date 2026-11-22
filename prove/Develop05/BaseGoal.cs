abstract class BaseGoal
{
    private string _name;
    private string _description;
    private string _goalType;
    private int _numberOfPoints;
    private bool _status;

    protected BaseGoal(string name, string description, int points, bool status, string goalType)
    {
        _name = name;
        _description = description;
        _numberOfPoints = points;
        _status = status;
        _goalType = goalType;
    }

    protected string Name => _name;
    protected string Description => _description;
    protected bool Status => _status;

    protected int GetPoints() => _numberOfPoints;

    protected int MarkComplete()
    {
        _status = true;
        return _numberOfPoints;
    }

    protected void SetStatus(bool status) => _status = status;

    public virtual string GetConsoleString()
    {
        string mark = _status ? "X" : " ";
        return $"[{mark}] {_name}: {_description} ({_numberOfPoints} points)";
    }

    public abstract int RecordEvent();
    public abstract string GetFileSystemString();

    protected static string Clean(string value)
    {
        return (value ?? "").Replace("|", "/");
    }

    protected static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    protected static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Enter a non-negative whole number.");
        }
    }
}
