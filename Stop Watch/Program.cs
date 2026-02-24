namespace Stop_Watch
{
    public static class Watch
    {
        private static DateTime _startTime;
        private static DateTime _stopTime;
        private static bool _isRunning = false;

        public static void StartTheStopWatch()
           {
            _startTime = DateTime.Now;
            _isRunning = true;
            Console.WriteLine("Started...");
        }
        public static void StopTheStopWatch()
            {
            _stopTime = DateTime.Now;
            _isRunning = false;
            Console.WriteLine("Stopped.");
        }
        public static int Duration { get {
                if (_isRunning)
                    return (int)(DateTime.Now - _startTime).TotalSeconds;

                return (int)(_stopTime - _startTime).TotalSeconds;
            } }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("========================================");
            Console.WriteLine("       ⏱️  STOPWATCH PRO MENU  ⏱️       ");
            Console.WriteLine("========================================");
            Console.ResetColor();

            Console.WriteLine("  [1] 🟢 Start ");
            Console.WriteLine("  [2] 🔴 Stop ");
            Console.WriteLine("  [3] 📑 Show Duration ");
            Console.WriteLine("  [4] 🚪 Exit ");
            int choose;
            do
            {
                var isGood = int.TryParse(Console.ReadLine(), out int x);
                if (x == 1)
                {
                    Watch.StartTheStopWatch();
                }
                if (x == 2)
                {
                    Watch.StopTheStopWatch();
                }
                if (x == 3)
                {
                    Console.WriteLine($"Duration: {Watch.Duration} seconds");
                }
                if (x == 4)
                {
                    return;
                }
            } while (true);
        }
    }
}
