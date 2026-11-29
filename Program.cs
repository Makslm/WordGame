using System;

namespace Task1
{
    internal class Program
    {
        private const int MinLengthBaseWord = 8;
        private const int MaxLengthBaseWord = 30;

        private static GameSession? _session;
        private static ScoreRepository? _repository;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                Console.WriteLine("\nВыход из игры...");
                if (_session != null && _repository != null)
                {
                    _session.ForceEndGame();
                    _repository.Save();
                }
                Environment.Exit(0);
            };

            string language = Localization.SelectLanguage();
            _repository = new ScoreRepository(language);

            Console.WriteLine($"{Localization.GetText(language, "EnterPlayerName")} 1:");
            string p1Name = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(p1Name)) p1Name = "Player 1";

            Console.WriteLine($"{Localization.GetText(language, "EnterPlayerName")} 2:");
            string p2Name = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrWhiteSpace(p2Name)) p2Name = "Player 2";

            Player player1 = _repository.GetOrCreatePlayer(p1Name);
            Player player2 = _repository.GetOrCreatePlayer(p2Name);

            string baseWord = SetBaseWord(language);
            _session = new GameSession(baseWord, language, player1, player2, _repository);

            Console.WriteLine($"\n{Localization.GetText(language, "GameStarted")} {player1.Name} VS {player2.Name}");

            _session.Start();

            _repository.Save();
            Console.WriteLine($"\n{Localization.GetText(language, "GameOver")} {Localization.GetText(language, "PressAnyKey")}");
            Console.ReadKey();
        }

        static string SetBaseWord(string language)
        {
            Console.WriteLine(Localization.GetText(language, "EnterBaseWord"));
            string? input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine("\nВыход из игры.");
                Environment.Exit(0);
            }

            string baseWord = input.Trim().ToLower();

            if (baseWord.Length < MinLengthBaseWord || baseWord.Length > MaxLengthBaseWord)
            {
                Console.WriteLine(Localization.GetText(language, "InvalidBaseWord"));
                return SetBaseWord(language);
            }

            return baseWord;
        }
    }
}