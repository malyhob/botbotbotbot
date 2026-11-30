using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic;

namespace botbot;

// bog standard sql
// have you ever queried with your life on the line?
static class DatabaseManager
{
    private static string ConnectionString = "Data Source=botbot.db";
    private const string InsertQuery = @"
        INSERT into {table} (Field)
        VALUES ($value);
    ";
    private const string PeakUpsertQuery = @"
        INSERT into PeakBoard (Message,Sent,Reactions)
        VALUES ($msg,$sent,$reactions)
        ON CONFLICT(Message) DO UPDATE SET
            Reactions = $reactions
    ";

    private const string DeleteQuery = @"
        DELETE from {table}
        WHERE Field = $value   
    ";
    private const string UserUpsertQuery = @"
        INSERT into Users (Id, Name, Points) 
        VALUES ($id, $name, $points) 
        ON CONFLICT(Id) DO UPDATE SET 
            Name = $name, 
            Points = $points
    "; // todo: don't hardcode
    
    private static async Task<SqliteConnection> OpenAsync()
    {
        SqliteConnection connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    public static List<object[]> ParseReader(SqliteDataReader reader)
    {
        List<object[]> re = new();
        while (reader.Read())
        {
            var line = new object[reader.FieldCount];
            for (int i = 0; i<reader.FieldCount; i++)
            {
                line[i] = reader.GetValue(i);
            }
            re.Add(line);
        }
        return re;
    }

    public static async Task<List<object[]>> ExecuteReaderAsync(string commandText,IEnumerable<SqliteParameter>? parameters)
    {
        using (SqliteConnection connection = await OpenAsync())
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = commandText;
                if (parameters != null) command.Parameters.AddRange(parameters);

                return ParseReader(await command.ExecuteReaderAsync());
            }
        }
    }

    public static async Task<object?> ExecuteScalarAsync(string commandText, IEnumerable<SqliteParameter>? parameters)
    {
        using (SqliteConnection connection = await OpenAsync())
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = commandText;
                if (parameters != null) command.Parameters.AddRange(parameters);

                return await command.ExecuteScalarAsync();
            }
        }
    }

    public static async Task Insert(string into, object value)
    {
        SqliteParameter[] param = { new SqliteParameter("$value", value) };

        string query = InsertQuery.Replace("{table}",into);
        await ExecuteScalarAsync(query,param);
    }

    public static async Task Delete(string into, object value)
    {
        SqliteParameter[] param = { new SqliteParameter("$value", value) };

        string query = DeleteQuery.Replace("{table}",into);
        await ExecuteScalarAsync(query,param);
    }

    public static async Task UpsertUser(ulong id, string name, int points) // todo: don't hardcode it
    {
        SqliteParameter[] param = new SqliteParameter[3];
        param[0] = new SqliteParameter("$id",id);
        param[1] = new SqliteParameter("$name",name);
        param[2] = new SqliteParameter("$points",points);

        await ExecuteScalarAsync(UserUpsertQuery,param);
    }

    public static async Task UpsertPeak(ulong message, ulong sent, int reactions) // todo: don't hardcode this either
    {
        SqliteParameter[] param = new SqliteParameter[3];
        param[0] = new SqliteParameter("$msg",message);
        param[1] = new SqliteParameter("$sent",sent);
        param[2] = new SqliteParameter("$reactions",reactions);

        await ExecuteScalarAsync(PeakUpsertQuery,param);
    }

    public static async Task SetupAsync(string cheese)
    {
        ConnectionString = "Data Source="+cheese;
        using (SqliteConnection connection = await OpenAsync())
        {
            using (SqliteCommand command = connection.CreateCommand())
            {
                command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY,
                    Name TEXT NOT NULL,
                    Points INTEGER NOT NULL DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS Ids (
                    Field INTEGER PRIMARY KEY
                );
                CREATE TABLE IF NOT EXISTS Channels (
                    Field TEXT PRIMARY KEY
                );
                CREATE TABLE IF NOT EXISTS PeakBoard (
                    Message INTEGER PRIMARY KEY,
                    Sent INTEGER NOT NULL,
                    Reactions INTEGER NOT NULL DEFAULT 0
                );
                ";

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    
}