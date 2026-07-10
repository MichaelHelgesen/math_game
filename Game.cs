public class Game
{
    public int GameNumber { get; set; }
    public int GameScore { get; set; }
    public string GameType { get; set; }

    public Game(int gameNumber, int gameScore, string gameType)
    {
        this.GameNumber = gameNumber;
        this.GameScore = gameScore;
        this.GameType = gameType;
    }
}