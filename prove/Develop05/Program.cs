class Program
{
    static void Main(string[] args)
    {
        Goals goals = new();
        Menu menu = new();
        int choice;

        do
        {
            goals.DisplayScore();
            choice = menu.DisplayMenu();

            switch (choice)
            {
                case 1:
                    goals.AddGoal();
                    break;
                case 2:
                    goals.DisplayGoals();
                    break;
                case 3:
                    goals.SaveGoals();
                    break;
                case 4:
                    goals.LoadGoals();
                    break;
                case 5:
                    goals.RecordEvent();
                    break;
            }
        } while (choice != 6);
    }
}
