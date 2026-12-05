using System;
using System.Linq;

namespace WordGame
{
    public class CommandProcessor
    {
        private readonly ScoreRepository _repository;

        public CommandProcessor(ScoreRepository repository)
        {
            _repository = repository;
        }

        public bool TryProcessCommand(string input, GameSession session)
        {
            if (!input.StartsWith("/")) return false;

            switch (input.ToLower())
            {
                case "/show-words":
                    Console.WriteLine($"\n{Localization.GetText(session.Language, "ShowWords")}:");
                    Console.WriteLine(session.UsedWords.Count == 0 ? " - " : string.Join(", ", session.UsedWords));
                    break;

                case "/score":
                    Console.WriteLine($"\n{Localization.GetText(session.Language, "Score")}:");
                    Console.WriteLine($"{session.Player1.Name}: {session.Player1.Wins} {Localization.GetText(session.Language, "Wins")}, {session.Player1.Losses} {Localization.GetText(session.Language, "Losses")}");
                    Console.WriteLine($"{session.Player2.Name}: {session.Player2.Wins} {Localization.GetText(session.Language, "Wins")}, {session.Player2.Losses} {Localization.GetText(session.Language, "Losses")}");
                    break;

                case "/total-score":
                    Console.WriteLine($"\n{Localization.GetText(session.Language, "TotalScore")}:");
                    var allPlayers = _repository.GetAllPlayers().OrderByDescending(p => p.Wins);
                    foreach (var p in allPlayers)
                    {
                        Console.WriteLine($"{p.Name}: {p.Wins} {Localization.GetText(session.Language, "Wins")}, {p.Losses} {Localization.GetText(session.Language, "Losses")}");
                    }
                    break;

                default:
                    Console.WriteLine(Localization.GetText(session.Language, "UnknownCommand"));
                    break;
            }
            return true;
        }
    }
}