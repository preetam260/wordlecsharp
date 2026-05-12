public class Program
{
    static void Main(string[] args)
    {
        try
        {
            Game game = new Game();
            game.Start();
        }
        catch(Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        
    }
}