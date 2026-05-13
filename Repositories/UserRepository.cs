using Npgsql;
using wordle.Database;
using wordle.Models;

namespace wordle.Repositories;

public class UserRepository
{
    DbConnection dbconn = new DbConnection();
    
    public void RegisterUser(User user)
    {
        using NpgsqlConnection conn = dbconn.GetConnection();
        conn.Open();

        string query = $"insert into users(username, password) values('{user.Username}', '{user.Password}')";
        NpgsqlCommand command = new NpgsqlCommand(query, conn);
        command.ExecuteNonQuery();
    }

    public User Login(string username, string password)
    {
        using NpgsqlConnection conn = dbconn.GetConnection();
        conn.Open();

        string query = $"select * from users where username = '{username}' and password = '{password}'";
        NpgsqlCommand command = new NpgsqlCommand(query, conn);
        using NpgsqlDataReader datareader = command.ExecuteReader();

        if(datareader.Read())
        {
            return new User
            {
                Id = Convert.ToInt32(datareader["id"]),
                Username = datareader["username"].ToString(),
                Password = datareader["password"].ToString()
            };
        }

        return null; // shouldnt return new User() - meaning invalid credentials will always pass

    }
}