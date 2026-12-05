using System;
using System.Text;
using System.Threading;

namespace WordGame
{
    public class ConsoleInput
    {
        private const int PollingDelayMs = 10;

        public string? ReadLineWithTimer(System.Timers.Timer timer, Func<bool> isGameOver)
        {
            var buffer = new StringBuilder();
            while (timer.Enabled && !isGameOver())
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true);
                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return buffer.ToString();
                    }
                    if (key.Key == ConsoleKey.Backspace && buffer.Length > 0)
                    {
                        buffer.Length--;
                        Console.Write("\b \b");
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        buffer.Append(key.KeyChar);
                        Console.Write(key.KeyChar);
                    }
                }
                else Thread.Sleep(PollingDelayMs);
            }
            return null;
        }
    }
}