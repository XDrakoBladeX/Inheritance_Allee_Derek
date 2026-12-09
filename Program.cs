using System;

// Abstract parent class
abstract class Game
{
    // Automatic properties
    public string ESRB { get; set; }
    public string Title { get; set; }

    // Constructor
    public Game(string esrb, string title)
    {
        ESRB = esrb;
        Title = title;
    }

    // Displays when the game is starting
    public void PlayGame()
    {
        Console.WriteLine($"{Title} is Starting");
    }

    // Abstract method that child classes must implement
    public abstract string Describe();
}

// Child class that inherits from Game
class FPS : Game
{
    // Calls the parent class constructor
    public FPS(string esrb, string title) : base(esrb, title)
    {
    }

    // Implements the abstract Describe method
    public override string Describe()
    {
        return $"{Title} is a FPS game rated {ESRB}.";
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creates an FPS game object
        FPS game = new FPS("M", "Call of Battle");

        // Displays the game description
        Console.WriteLine(game.Describe());

        // Starts the game
        game.PlayGame();
    }
}