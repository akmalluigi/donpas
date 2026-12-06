namespace DontPass
{
    /// <summary>Run-wide state that survives scene loads (day index and mistake counters).</summary>
    public static class GameSession
    {
        public static int DayIndex;
        public static int AnomalyPassed;
        public static int HumanRejected;
        public static int AnomaliesStopped;
        public static int HumansAccepted;
        public static string EndReason = "";

        public static void NewGame()
        {
            DayIndex = 0;
            AnomalyPassed = 0;
            HumanRejected = 0;
            AnomaliesStopped = 0;
            HumansAccepted = 0;
            EndReason = "";
        }
    }

    /// <summary>Counters for a single day, shown on the daily report.</summary>
    public class DayStats
    {
        public int inspected;
        public int humansAccepted;
        public int humansRejected;
        public int anomaliesPassed;
        public int anomaliesStopped;
        public int anomaliesNeutralized;
    }
}
