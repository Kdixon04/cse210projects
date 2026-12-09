class BreathingActivity : BaseActivity
{
    public BreathingActivity()
        : base("Breathing Activity", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.") { }

    public void RunActivity()
    {
        StartActivity();
        while (!HasTimerExpired())
        {
            int inSeconds = Math.Min(4, SecondsRemaining());
            if (inSeconds > 0) RunCountDownMessage("Breathe in...", inSeconds);
            int outSeconds = Math.Min(6, SecondsRemaining());
            if (outSeconds > 0) RunCountDownMessage("Breathe out...", outSeconds);
        }
        EndActivity();
    }
}
