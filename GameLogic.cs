public static class GameLogic
{
    private static void PlayGame(int selectedGame)
    {
        var (operand, gameType) = selectedGame switch
        {
            1 => ("+", "addition"),
            2 => ("*", "multiplication"),
            3 => ("/", "division"),
            _ => ("-", "subtraction"),
        };
        Console.Clear();
        Console.WriteLine($"You chose {gameType}!\nTry to solve five math problems in a row\nPress enter when ready!");

        // Hvordan vente på enter-tast:
        while (Console.ReadKey(true).Key != ConsoleKey.Enter)
        {
            // Ignorerer alle andre taster lydløst
        }

        int gameRounds = 1;
        int gameNumber = 1;
        int gameScore = 0;

        Game game = new Game(gameNumber: gameNumber, gameScore: gameScore, gameType: gameType);


        do
        {
            Console.WriteLine(gameRounds);
            gameRounds++;
            game.GameScore++;
        }
        while (gameRounds < 6);

        Console.WriteLine(game.GameScore);

    }

    private static void PresentMenu(string playerName)
    {
        Console.Clear();
        int selectedGame = 0;

        do
        {
            Console.Clear();
            Console.WriteLine($"Choose your math game {playerName}\n");
            Console.WriteLine("Press 1 for addition (+)\nPress 2 for multiplication (*)");
            Console.WriteLine("Press 3 for division (/)\nPress 4 for subtraction (-)\n");
            Console.WriteLine("Press ESC to quit");

            try
            {
                selectedGame = int.Parse(Console.ReadLine());
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        while
        (selectedGame > 4 || selectedGame < 1);

        PlayGame(selectedGame);
    }
    public static void StartGame()
    {

        Console.WriteLine("Welcome to the Math Game!");
        Console.Write("Please enter your name, or press ESC-key to exit(todo): ");

        string playerName = Console.ReadLine();

        PresentMenu(playerName);
    }
}