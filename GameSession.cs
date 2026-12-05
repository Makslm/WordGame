using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace WordGame
{
    public class GameSession
    {
        public string BaseWord { get; init; }
        public Language Language { get; init; }
        public Player Player1 { get; init; }
        public Player Player2 { get; init; }
        public Player CurrentPlayer { get; private set; }

        private readonly List<string> _usedWords = new();
        public IReadOnlyList<string> UsedWords => _usedWords;

        private readonly CommandProcessor _commandProcessor;
        private const int TurnTimeLimitMs = 15000;
        private const int PollingDelayMs = 10;
        private bool _isGameOver = false;

        public GameSession(string baseWord, Language language, Player player1, Player player2, ScoreRepository repository)
        {
            BaseWord = baseWord;
            Language = language;
            Player1 = player1;
            Player2 = player2;
            CurrentPlayer = Player1;
            _commandProcessor = new CommandProcessor(repository);
        }

        public void Start()
        {
            while (!_isGameOver)
            {
                Console.WriteLine($"\n{Localization.GetText(Language, "WordsList")}: [{string.Join(", ", UsedWords)}]");
                Console.WriteLine($"{Localization.GetText(Language, "BaseWord")}: {BaseWord}");

                string? validWord = GetWordWithTimer();

                if (validWord == null)
                {
                    if (!_isGameOver)
                    {
                        Console.WriteLine(Localization.GetText(Language, "TimeOut"));
                    }
                    EndGame();
                    return;
                }

                AddWord(validWord);
                SwitchPlayer();
                Console.WriteLine(Localization.GetText(Language, "Success"));
            }
        }

        public void ForceEndGame()
        {
            EndGame();
        }

        private void EndGame()
        {
            if (_isGameOver) return;
            _isGameOver = true;

            Player winner = (CurrentPlayer == Player1) ? Player2 : Player1;
            CurrentPlayer.AddLoss();
            winner.AddWin();

            Console.WriteLine($"\n{Localization.GetText(Language, "Winner")} {winner.Name}!");
        }

        public void AddWord(string word)
        {
            _usedWords.Add(word);
        }

        public void SwitchPlayer()
        {
            CurrentPlayer = (CurrentPlayer == Player1) ? Player2 : Player1;
        }

        private string? GetWordWithTimer()
        {
            bool isTimeOut = false;
            using var timer = new System.Timers.Timer(TurnTimeLimitMs);
            timer.AutoReset = false;
            timer.Elapsed += (_, _) => isTimeOut = true;
            timer.Start();

            while (!isTimeOut && !_isGameOver)
            {
                Console.WriteLine($"{Localization.GetText(Language, "EnterWord")} {CurrentPlayer.Name}");
                string? input = ReadLineWithTimer(timer);

                if (input == null || _isGameOver) return null;

                string word = input.Trim().ToLower();

                if (_commandProcessor.TryProcessCommand(word, this))
                {
                    continue;
                }

                if (!IsValid(word)) { Console.WriteLine(Localization.GetText(Language, "WordNotValid")); continue; }
                if (!CanConstructWord(word)) { Console.WriteLine(Localization.GetText(Language, "WordConstruct")); continue; }
                if (!IsUnique(word)) { Console.WriteLine(Localization.GetText(Language, "WordExist")); continue; }

                timer.Stop();
                return word;
            }

            return null;
        }

        private string? ReadLineWithTimer(System.Timers.Timer timer)
        {
            var buffer = new StringBuilder();
            while (timer.Enabled && !_isGameOver)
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

        private bool IsValid(string word) =>
            !string.IsNullOrEmpty(word) && Language switch
            {
                Language.Russian => word.All(c => (c >= 'а' && c <= 'я') || c == 'ё'),
                Language.English => word.All(c => c >= 'a' && c <= 'z'),
                _ => false
            };

        private bool IsUnique(string word) => word != BaseWord && !UsedWords.Contains(word);
        private bool CanConstructWord(string word) => word.Length <= BaseWord.Length && word.Distinct().All(c => word.Count(x => x == c) <= BaseWord.Count(x => x == c));
    }
}