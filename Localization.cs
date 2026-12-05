using System;

namespace WordGame
{
    public static class Localization
    {
        public static Language SelectLanguage()
        {
            Console.WriteLine("Select Language / Выберите язык: (1 - Русский, 2 - English)");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            return input switch
            {
                "1" or "ru" => Language.Russian,
                "2" or "eng" => Language.English,
                _ => SelectLanguage()
            };
        }

        public static string GetText(Language lang, string key) => (lang, key) switch
        {
            (Language.Russian, "EnterBaseWord") => "Введите исходное слово (от 8 до 30 букв):",
            (Language.English, "EnterBaseWord") => "Enter the base word (8 to 30 letters):",

            (Language.Russian, "BaseWord") => "Базовое слово",
            (Language.English, "BaseWord") => "Base word",

            (Language.Russian, "InvalidBaseWord") => "Неверная длина",
            (Language.English, "InvalidBaseWord") => "Invalid length",

            (Language.Russian, "WordNotValid") => "Слово не корректно",
            (Language.English, "WordNotValid") => "Word is not valid",

            (Language.Russian, "EnterWord") => "Введите слово. Очередь игрока",
            (Language.English, "EnterWord") => "Enter word. Player's turn",

            (Language.Russian, "Success") => "Успех. Слово было добавлено",
            (Language.English, "Success") => "Success. Word has been added",

            (Language.Russian, "WordExist") => "Слово уже было введено",
            (Language.English, "WordExist") => "Word has already been written",

            (Language.Russian, "WordConstruct") => "Слово должно состоять из букв базового слова",
            (Language.English, "WordConstruct") => "Word must consist of letters from base word",

            (Language.Russian, "WordsList") => "Список использованных слов",
            (Language.English, "WordsList") => "List of used words",

            (Language.Russian, "TimeOut") => "Время вышло!",
            (Language.English, "TimeOut") => "Time is up!",

            (Language.Russian, "Winner") => "Победил Игрок",
            (Language.English, "Winner") => "Winner is Player",

            (Language.Russian, "Score") => "Счет игрока",
            (Language.English, "Score") => "Player score",

            (Language.Russian, "TotalScore") => "Общий счет всех игроков",
            (Language.English, "TotalScore") => "Total score of all players",

            (Language.Russian, "ShowWords") => "Слова в текущей игре",
            (Language.English, "ShowWords") => "Words in current game",

            (Language.Russian, "Wins") => "побед",
            (Language.English, "Wins") => "wins",

            (Language.Russian, "Losses") => "поражений",
            (Language.English, "Losses") => "losses",

            (Language.Russian, "EnterPlayerName") => "Введите имя игрока",
            (Language.English, "EnterPlayerName") => "Enter player name",

            (Language.Russian, "GameStarted") => "Игра началась!",
            (Language.English, "GameStarted") => "Game started!",

            (Language.Russian, "GameOver") => "Игра окончена. Статистика сохранена.",
            (Language.English, "GameOver") => "Game over. Statistics saved.",

            (Language.Russian, "PressAnyKey") => "Нажмите любую клавишу...",
            (Language.English, "PressAnyKey") => "Press any key...",

            (Language.Russian, "UnknownCommand") => "Неизвестная команда.",
            (Language.English, "UnknownCommand") => "Unknown command.",

            (Language.Russian, "ErrorReading") => "Ошибка при чтении:",
            (Language.English, "ErrorReading") => "Error reading:",

            (Language.Russian, "ErrorSaving") => "Ошибка при сохранении:",
            (Language.English, "ErrorSaving") => "Error saving:",

            (Language.Russian, "ExitGame") => "Выход из игры...",
            (Language.English, "ExitGame") => "Exiting game...",

            (Language.Russian, "InvalidName") => "Имя не может быть пустым. Попробуйте снова.",
            (Language.English, "InvalidName") => "Name cannot be empty. Try again.",

            _ => key
        };
    }
}