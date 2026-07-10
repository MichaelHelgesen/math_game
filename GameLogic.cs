public static class GameLogic
{
    private static void PresentMenu(string playerName)
    {
        int selectedGame = 0;

        do
        {
            Console.WriteLine($"Choose your math game {playerName}");
            Console.WriteLine("Press 1 for addition\nPress 2 for multiplication");
            Console.WriteLine("Press 3 for division\nPress 4 for subtraction");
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

        // Press 1,2,3 or 4 for +, -, * or /
        // ESC for exit
    }
    public static void StartGame()
    {

        Console.WriteLine("Welcome to the Math Game!");
        Console.Write("Please enter your name, or press ESC-key to exit(todo): ");
        // Hvorfor sier VS at dette er int? Fordi 
        string playerName = Console.ReadLine();

        PresentMenu(playerName);
    }

}