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

		public string? TryProcessCommand(string input, GameSession session)
		{
			if (!input.StartsWith("/")) return null;

			switch (input.ToLower())
			{
				case "/show-words":
					string words = session.UsedWords.Count == 0 ? " - " : string.Join(", ", session.UsedWords);
					return $"\n{Localization.GetText(session.Language, "ShowWords")}:\n{words}";

				case "/score":
					return $"\n{Localization.GetText(session.Language, "Score")}:\n" +
						   $"{session.Player1.Name}: {session.Player1.Wins} {Localization.GetText(session.Language, "Wins")}, {session.Player1.Losses} {Localization.GetText(session.Language, "Losses")}\n" +
						   $"{session.Player2.Name}: {session.Player2.Wins} {Localization.GetText(session.Language, "Wins")}, {session.Player2.Losses} {Localization.GetText(session.Language, "Losses")}";

				case "/total-score":
					var allPlayers = _repository.GetAllPlayers().OrderByDescending(p => p.Wins);
					string total = $"\n{Localization.GetText(session.Language, "TotalScore")}:\n";
					foreach (var p in allPlayers)
					{
						total += $"{p.Name}: {p.Wins} {Localization.GetText(session.Language, "Wins")}, {p.Losses} {Localization.GetText(session.Language, "Losses")}\n";
					}
					return total;

				default:
					return Localization.GetText(session.Language, "UnknownCommand");
			}
		}
	}
}