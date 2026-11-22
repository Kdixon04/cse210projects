class SimpleGoal : BaseGoal
{
    public SimpleGoal(string name, string description, int points, bool status)
        : base(name, description, points, status, "simple")
    {
    }

    public SimpleGoal()
        : this(
            ReadText("What is the name of your goal? "),
            ReadText("What is the description of your goal? "),
            ReadInt("What are the points for this goal? "),
            false)
    {
    }

    public override int RecordEvent()
    {
        return Status ? 0 : MarkComplete();
    }

    public override string GetFileSystemString()
    {
        return $"simple|{Clean(Name)}|{Clean(Description)}|{GetPoints()}|{Status}";
    }
}
