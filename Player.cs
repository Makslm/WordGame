namespace WordGame
{
    public class Player
    {
        public string Name { get; init; }
        public int Wins { get; private set; }
        public int Losses { get; private set; }

        public Player(string name, int wins = 0, int losses = 0)
        {
            Name = name;
            Wins = wins;
            Losses = losses;
        }

        public void AddWin()
        {
            Wins++;
        }

        public void AddLoss()
        {
            Losses++;
        }
    }
}