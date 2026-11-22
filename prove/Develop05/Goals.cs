class Goals
{
    private List<BaseGoal> _goals = new();
    private string _filename = "goals.txt";
    private int _totalScore;
    public void AddGoal(BaseGoal goal) => _goals.Add(goal);
    public void AddGoal()
    { int type = new Menu().DisplayCreateGoalMenu(); AddGoal(type == 1 ? new SimpleGoal() : type == 2 ? new EternalGoal() : new ChecklistGoal()); Console.WriteLine("Goal created."); }
    public void LoadGoals()
    {
        ObtainFileName("Enter the file name to load: "); if (!File.Exists(_filename)) { Console.WriteLine("File not found."); return; }
        string[] lines = File.ReadAllLines(_filename); if (lines.Length == 0) return; int.TryParse(lines[0], out _totalScore); _goals.Clear();
        foreach (string line in lines.Skip(1))
        { 
        string[] p = line.Split('|'); try { 
            if (p[0] == "simple") 
            AddGoal(new SimpleGoal(p[1], p[2], int.Parse(p[3]), bool.Parse(p[4]))); 
            else if (p[0] == "eternal") 
            AddGoal(new EternalGoal(p[1], p[2], int.Parse(p[3]), false, p.Length > 5 ? int.Parse(p[5]) : 0)); 
            else if (p[0] == "checklist") 
            AddGoal(new ChecklistGoal(p[1], p[2], int.Parse(p[3]), bool.Parse(p[4]), int.Parse(p[5]), int.Parse(p[6]), int.Parse(p[7]))); 
            } 
            catch (FormatException) { Console.WriteLine("Skipped invalid saved goal."); } catch (IndexOutOfRangeException) 
            { 
                Console.WriteLine("Skipped invalid saved goal."); 
            } 
            }
        Console.WriteLine("Goals loaded.");
    }
    public void SaveGoals()
    { ObtainFileName("Enter the file name to save: "); List<string> lines = new() { _totalScore.ToString() }; lines.AddRange(_goals.Select(g => g.GetFileSystemString())); File.WriteAllLines(_filename, lines); Console.WriteLine("Goals saved."); }
    public void DisplayGoals()
    { if (_goals.Count == 0) Console.WriteLine("No goals have been created."); for (int i = 0; i < _goals.Count; i++) Console.WriteLine($"{i + 1}. {_goals[i].GetConsoleString()}"); }
    public void DisplayScore() => Console.WriteLine($"\nYour score is: {_totalScore}");
    public void RecordEvent()
    { if (_goals.Count == 0) 
    { Console.WriteLine("No goals have been created."); 
    return; 
    } 
    
    DisplayGoals(); 
    Console.Write("Which goal did you accomplish? "); 
    if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > _goals.Count) 
    { 
        Console.WriteLine("Invalid goal selection."); 
        return; 
    } 
    int earned = _goals[choice - 1].RecordEvent(); _totalScore += earned; 
    Console.WriteLine(earned == 0 ? "That goal is already complete." : $"You earned {earned} points."); 
    }
    private void ObtainFileName(string prompt) { Console.Write(prompt); string value = Console.ReadLine() ?? ""; if (!string.IsNullOrWhiteSpace(value)) _filename = value; }
}
