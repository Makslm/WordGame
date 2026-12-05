using System;

namespace WordGame
{
    internal class Program
    {
        private const int MinLengthBaseWord = 8;
        private const int MaxLengthBaseWord = 30;
        private const int PlayerOneId = 1;
        private const int PlayerTwoId = 2;

        private static GameSession? _session;
        private static ScoreRepository? _repository;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Language language = Localization.SelectLanguage();
            _repository = new ScoreRepository(language);

            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                Console.WriteLine($"\n{Localization.GetText(language, "ExitGame")}");
                if (_session != null && _repository != null)
                {
                    _session.ForceEndGame();
                    _repository.Save();
                }
                Environment.Exit(0);
            };

            string p1Name = GetPlayerName(language, PlayerOneId);
            string p2Name = GetPlayerName(language, PlayerTwoId);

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

        static string GetPlayerName(Language language, int playerNumber)
        {
            while (true)
            {
                Console.WriteLine($"{Localization.GetText(language, "EnterPlayerName")} {playerNumber}:");
                string name = (Console.ReadLine() ?? "").Trim();

                if (!string.IsNullOrWhiteSpace(name))
                {
                    return name;
                }

                Console.WriteLine(Localization.GetText(language, "InvalidName"));
            }
        }

        static string SetBaseWord(Language language)
        {
            Console.WriteLine(Localization.GetText(language, "EnterBaseWord"));
            string? input = Console.ReadLine();

            if (input == null)
            {
                Console.WriteLine($"\n{Localization.GetText(language, "ExitGame")}");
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