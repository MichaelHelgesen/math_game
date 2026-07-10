public static class GameLogic
{
    private static void PlayGame(int selectedGame)
    {
        string operand = selectedGame switch
        {
            1 => "+",
            2 => "*",
            3 => "/",
            _ => "-",
        };
        Console.Clear();
        Console.WriteLine($"Chosen operand is {operand}");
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