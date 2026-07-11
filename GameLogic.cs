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

        while (Console.ReadKey(true).Key != ConsoleKey.Enter)
        {
            // Ignorerer alle andre taster lydløst
        }

        int gameRounds = 1;
        int gameNumber = 1;
        int gameScore = 0;

        Game game = new Game
        {
            GameNumber = 1,
            GameType = operand
        };

        do
        {
            var a = Random.Shared.Next(1, 10);
            int b = Random.Shared.Next(1, 10); ;
            
            Console.Clear();
            Console.WriteLine($"Question {gameRounds}/5: What is {a} {operand} {b}?");
            
            int answer = int.Parse(Console.ReadLine());
            
            int correctAnswer = 0;

            if (selectedGame == 1)
                correctAnswer = a + b;
            
            else if (selectedGame == 2)
                correctAnswer = a * b;
            
            else if (selectedGame == 3)
                correctAnswer = a / b;
            
            else selectedGame = a - b;

            MathQuestion newTask = new MathQuestion
            {
                QuestionText = $"{a} {operand} {b}",
                CorrectAnswer = correctAnswer,
                PlayerAnswer = answer
            };

            if (newTask.IsCorrect)
            {
                gameScore++;
            }

            game.Questions.Add(newTask);
            gameRounds++;
        }
        while (gameRounds < 6);

        Console.Clear();
        Console.WriteLine($"Game over for game number {gameNumber}. You scored {gameScore} points.\nHere are the results:\n");

        foreach (var q in game.Questions)
        {
            Console.WriteLine($"{q.QuestionText} = {q.CorrectAnswer}\tYour answer: {q.PlayerAnswer}");
        }
        Console.WriteLine("\nDo you want to play again? (Y/N)");

        //PresentMenu("mikke");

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