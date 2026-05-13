using Npgsql;
using wordle.Database;
using wordle.Models;

namespace wordle.Repositories;

public class ScoreRepository
{
    DbConnection dbconn = new DbConnection();

    public void AddScore(Score score)
    {
        using NpgsqlConnection npgsqlConnection = dbconn.GetConnection();
        npgsqlConnection.Open();

        string query = $"insert into scores(UserId, PlayerScore) values('{score.UserId}', '{score.PlayerScore}')";
        using NpgsqlCommand command = new NpgsqlCommand(query, npgsqlConnection);
        command.ExecuteNonQuery();
    }
}