class EternalGoal : BaseGoal
{
    private int _numberOfCompletions;

    // Constructor shown in the UML diagram.
    public EternalGoal(string name, string description, int points,
        bool status, string goalType, int numberOfCompletions)
        : base(name, description, points, status, goalType)
    {
        _numberOfCompletions = numberOfCompletions;
    }

    // Constructor used when loading older saved files.
    public EternalGoal(string name, string description, int points,
        bool status, int numberOfCompletions)
        : this(name, description, points, status, "eternal", numberOfCompletions)
    {
    }

    public EternalGoal(string name, string description, int points)
        : this(name, description, points, false, "eternal", 0)
    {
    }

    public EternalGoal()
        : this(
            ReadText("What is the name of your goal? "),
            ReadText("What is the description of your goal? "),
            ReadInt("What are the points for this goal? "))
    {
    }

    public override int RecordEvent()
    {
        _numberOfCompletions++;
        return GetPoints();
    }

    public override string GetConsoleString()
    {
        return $"[ ] {Name}: {Description} ({GetPoints()} points) " +
               $"Completed {_numberOfCompletions} times";
    }

    public override string GetFileSystemString()
    {
        return $"eternal|{Clean(Name)}|{Clean(Description)}|" +
               $"{GetPoints()}|false|{_numberOfCompletions}";
    }
}
