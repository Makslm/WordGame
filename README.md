# Word Game (Слова)

A console application written in C# (.NET) as part of an internship assignment.

## Features
- **Object-Oriented Architecture:** Uses classes, encapsulation, and SOLID principles.
- **JSON Serialization:** Saves and loads player statistics using `System.Text.Json`.
- **Localization:** Supports Russian and English languages.
- **Timer:** Non-blocking timer implemented via `System.Timers.Timer` and `Console.ReadKey`.
- **Commands:** Supports `/show-words`, `/score`, and `/total-score` directly in-game.
- **Graceful Exit:** Handles `Ctrl+C` to automatically count a loss and save the result.
