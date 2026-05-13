using System.Text.RegularExpressions;
using Npgsql;
using wordle.Database;
using wordle.Repositories;

namespace wordle.Repositories;

public class WordRepository
{
    DbConnection dbconn = new DbConnection();

    public string GetRandomWord()
    {
        using NpgsqlConnection npgsqlConnection = dbconn.GetConnection();
        npgsqlConnection.Open();

        string query = $"select word from words order by random() limit 1";
        NpgsqlCommand npgsqlCommand = new NpgsqlCommand(query, npgsqlConnection);
        Object ret = npgsqlCommand.ExecuteScalar();
        return ret.ToString() ?? "";
    }   
}