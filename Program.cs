using wordle.Models;
using wordle.Repositories;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            UserRepository userRepository = new UserRepository();
            System.Console.WriteLine("type 1 for register 2 for login");
            string choice = Console.ReadLine();

            switch(choice)
            {
                case "1"://in case of a new registration
                    System.Console.WriteLine("Enter a username");
                    string username = Console.ReadLine();

                    System.Console.WriteLine("Enter a password");
                    string password = Console.ReadLine();
                    User newuser = new User{Username = username, Password = password};
                    userRepository.RegisterUser(newuser);
                    break;
                
                case "2": //in case user already has an account
                    User? user = null;

                    System.Console.WriteLine("Enter a username");
                    string usern = Console.ReadLine();

                    System.Console.WriteLine("Enter a password");
                    string passw = Console.ReadLine();

                    user = userRepository.Login(usern, passw);
                    if(user == null)
                    {
                        System.Console.WriteLine("invalid credentials");
                    } 
                    else
                    {
                        Game game = new Game(user);
                        game.Start();
                    }
                    break;
            }
        }
        catch(Exception ex) {
            Console.WriteLine(ex.Message); }
    }
}