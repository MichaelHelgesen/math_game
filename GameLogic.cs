public static class GameLogic
{

    // StartGame til Program.cs
    // PresentMenu -> MenuConstructor

    public static void StartGame()
    {
        string playerName;
        ConsoleKeyInfo tastInput;

        Console.WriteLine("-- Welcome to the Math Game! --");
        Console.Write("Please enter your name, or press ESC-key to exit(todo): ");

        while (Console.ReadKey(true).Key != ConsoleKey.Escape) {
            playerName = Console.ReadLine();
            PresentMenu(playerName, 1);
        }
    }

    private static void PresentMenu(string playerName, int gameNumber)
    {
        Console.Clear();
        int selectedGame = 0;
        ConsoleKeyInfo tastInput;

        List<string> allMenuChoices = new List<string> {
            "Press 1 for addition (+)",
            "Press 2 for multiplication (+)",
            "Press 3 for division (+)",
            "Press 4 for subtraction (+)",
            "Press 5 for game results",
            "Press Esc to quit"
        };

        List<string> activeMenuChoices = new List<string>();

        for (int i = 0; i < 4; i++)
        {
            activeMenuChoices.Add(allMenuChoices[i]);
        }

        if (gameNumber > 1)
            activeMenuChoices.Add(allMenuChoices[4]);
        
        activeMenuChoices.Add(allMenuChoices[5]);


        do
        {
            Console.Clear();
            foreach (string menuElement in activeMenuChoices)
            {
                Console.WriteLine(menuElement);
            }
            /*
            Console.WriteLine($"Choose your math game for game number {gameNumber}, {playerName}\n");
            Console.WriteLine("Press 1 for addition (+)\nPress 2 for multiplication (*)");
            Console.WriteLine("Press 3 for division (/)\nPress 4 for subtraction (-)\n");
            
            if (gameNumber > 1)
            {
                Console.WriteLine("Press 5 for game results\n");
            }
            */
            //Console.WriteLine("Press ESC to quit");

            do
            {
                tastInput = Console.ReadKey(intercept: true);

            } while ((int)char.GetNumericValue(tastInput.KeyChar) > activeMenuChoices.Count && tastInput.Key == ConsoleKey.Escape);

            if (tastInput.Key == ConsoleKey.Escape)
            {
                Environment.Exit(0);
            }
            
            selectedGame = (int)char.GetNumericValue(tastInput.KeyChar);
            /*
                        try
                        {
                            selectedGame = int.Parse(Console.ReadLine());
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
            */
        }
        while (selectedGame > 5 || selectedGame < 1);

        if (selectedGame < 5)
            PlayGame(selectedGame, playerName, gameNumber);
        else
            Console.Clear();

        foreach (var g in GameArchive)
        {
            Console.WriteLine($"Game number {g.GameNumber}");
            Console.WriteLine($"Question\tCorrect answer\tPlayer answer\tResult");
            int score;
            foreach (var question in g.Questions)
            {
                Console.WriteLine($"{question.QuestionText}\t\t{question.CorrectAnswer}\t\t{question.PlayerAnswer}\t\t{question.IsCorrect}");
                
            }
            Console.WriteLine($"\nScore: {g.GameScore} \n");
        }

        Console.WriteLine("\nPress enter to return to menu");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter)
        {
            // Ignorerer alle andre taster lydløst
        }

        PresentMenu(playerName, gameNumber);
    }


    private static List<Game> GameArchive = new List<Game>();
    private static void PlayGame(int selectedGame, string playerName, int gameNumber)
    {

        int gameRounds = 1;
        int gameScore = 0;
        var (operand, gameType) = selectedGame switch

        {
            1 => ("+", "addition"),
            2 => ("*", "multiplication"),
            3 => ("/", "division"),
            _ => ("-", "subtraction"),
        };

        Game game = new Game
        {
            GameNumber = gameNumber,
            GameType = gameType
        };

        Console.Clear();
        Console.WriteLine($"You chose {gameType}!\n\nTry to solve five math problems in a row\n\nPress enter when ready {playerName}!");

        while (Console.ReadKey(true).Key != ConsoleKey.Enter)
        {
            // Ignorerer alle andre taster lydløst
        }

        do
        {
            int a = Random.Shared.Next(1, 10);
            int b = Random.Shared.Next(1, 10);
            int c = a * b;

            Console.Clear();
            if (selectedGame == 3)
                Console.WriteLine($"Question {gameRounds}/5: What is {c} {operand} {a}?");

            else
                Console.WriteLine($"Question {gameRounds}/5: What is {a} {operand} {b}?");

            bool validAnswer = false;
            int answer = 0;

            do
            {
                try
                {
                    answer = int.Parse(Console.ReadLine());
                    validAnswer = true;

                }
                catch (FormatException ex)
                {   
                    Console.WriteLine($"Only use numbers. Please try again!");
                }
            }
            while (!validAnswer);




            int correctAnswer;

            if (selectedGame == 1)
                correctAnswer = a + b;

            else if (selectedGame == 2)
                correctAnswer = a * b;

            else if (selectedGame == 3)
                correctAnswer = c / a;

            else correctAnswer = a - b;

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
        game.GameScore = gameScore;
        GameArchive.Add(game);

        foreach (var q in game.Questions)
        {
            Console.WriteLine($"{q.QuestionText} = {q.CorrectAnswer}\tYour answer: {q.PlayerAnswer}");
        }

        Console.WriteLine("\nDo you want to play again? (Y/N): ");

        ConsoleKeyInfo tastInput;
        do
        {
            // tar imot tastetrykk uten at brukeren må trykke Enter
            tastInput = Console.ReadKey(intercept: true);
        } while (tastInput.Key != ConsoleKey.Y && tastInput.Key != ConsoleKey.N);


        if (tastInput.Key == ConsoleKey.Y)
        {
            PresentMenu(playerName, gameNumber + 1);
        }
        else if (tastInput.Key == ConsoleKey.N)
        {
            Console.WriteLine("Thanks for playing!");
            Environment.Exit(0);
        }


    }



}