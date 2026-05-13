using System;
using System.Runtime.ConstrainedExecution;
using wordle.Models;
using wordle.Repositories;

public class Game
{
    private Feedback feedback;
    private GenerateWord generateWord;
    private GuessValidator guessValidator;
    private string hiddenword;
    private int maxattempts = 6;
    private User user;
    private ScoreRepository scoreRepository;

    public Game(User user)
    {
        this.user = user;
        feedback = new Feedback();
        generateWord = new GenerateWord();
        guessValidator = new GuessValidator();
        scoreRepository = new ScoreRepository();
    }

    public void Start()
    {
        hiddenword = generateWord.GetRandomWord();
        StartGame();
    }

    public void StartGame()
    {
        int attemptnumber = 0;
        bool won = false;

        List<string> previousGuesses = new List<string>();

        for(int attempt = 1; attempt <= maxattempts; attempt++)
        {
            System.Console.WriteLine($"attempt {attempt}: Enter a guess");
            string guess = Console.ReadLine() ?? "";
            guess = guess.ToUpper();
            try
            {
                guessValidator.Validate(guess);
                if(previousGuesses.Contains(guess))
                {
                    throw new InvalidGuessException("You already guessed that word!");
                }
            }
            catch(InvalidGuessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                System.Console.WriteLine(ex.Message);
                Console.ResetColor();
                attempt--;
                continue;
            }
            previousGuesses.Add(guess);
            char[] feedb = feedback.GenerateFeedback(hiddenword, guess);
            foreach(char c in feedb)
            {
                if(c == 'X')
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    System.Console.Write(c);
                    Console.ResetColor();
                }
                else if(c == 'Y')
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    System.Console.Write(c);
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    System.Console.Write(c);
                    Console.ResetColor();
                }
            }
            System.Console.WriteLine();

            if(feedback.CorrectGuess(feedb))
            {
                won = true;
                attemptnumber = attempt;
                break;
            }
        }

        if(won)
        {
            Score score = new Score
            {
                UserId = user.Id,
                PlayerScore = 10 - attemptnumber, //static scoring
            };
            scoreRepository.AddScore(score);
            Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine("You have guessed the word");
            System.Console.WriteLine($"Score: '{score.PlayerScore}");
            string attemptComment = GetAttemptComment(attemptnumber);
            System.Console.WriteLine(attemptComment);
        }

        else
        {
            Score score = new Score
            {
                UserId = user.Id,
                PlayerScore = 0, // 0 in case of a loss
            };
            scoreRepository.AddScore(score);
            Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine($"Score: '{score.PlayerScore}");
            System.Console.WriteLine("youre out of guesses better luck next time");
            Console.ResetColor();
        }

    }

    public void ResetColor()
    {
        Console.ForegroundColor = ConsoleColor.White; // otherwise previous color continues
    }
    public string GetAttemptComment(int attemptnumber)
    {
        switch(attemptnumber)
        {
            case 1:
                return "Genius!";
            case 2:
                return "Excellent!";
            case 3:
                return "Great job!";
            case 4:
                return "Good work!";
            case 5:
                return "Nice try!";
            case 6:
                return "That was close!";
        }
        return "";
    }
}