using Npgsql;
namespace wordle.Database;

public class DbConnection
{
    private string connString = "Host=localhost;Port=5432;Username=username;Password=######;Database=gamedb";
    //                                                    your username here, password here
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connString);
    }
}