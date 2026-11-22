class ChecklistGoal : BaseGoal
{
    private int _numberOfCompletions;
    private int _maxGoals;
    private int _bonusPoints;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        bool status,
        int completions,
        int maxGoals,
        int bonusPoints)
        : base(name, description, points, status, "checklist")
    {
        _numberOfCompletions = completions;
        _maxGoals = Math.Max(1, maxGoals);
        _bonusPoints = bonusPoints;
    }

    public ChecklistGoal()
        : this(
            ReadText("What is the name of your goal? "),
            ReadText("What is the description of your goal? "),
            ReadInt("What are the points for each completion? "),
            false,
            0,
            ReadInt("How many times must this goal be completed? "),
            ReadInt("What is the bonus for completing it? "))
    {
    }

    public override string GetConsoleString()
    {
        string mark = Status ? "X" : " ";
        return $"[{mark}] {Name}: {Description} ({GetPoints()} points) " +
               $"Completed {_numberOfCompletions}/{_maxGoals} times; " +
               $"bonus {_bonusPoints}";
    }

    public override int RecordEvent()
    {
        if (Status)
        {
            return 0;
        }

        _numberOfCompletions++;
        int earned = GetPoints();

        if (_numberOfCompletions >= _maxGoals)
        {
            SetStatus(true);
            earned += _bonusPoints;
        }

        return earned;
    }

    public override string GetFileSystemString()
    {
        return $"checklist|{Clean(Name)}|{Clean(Description)}|{GetPoints()}|" +
               $"{Status}|{_numberOfCompletions}|{_maxGoals}|{_bonusPoints}";
    }
}
