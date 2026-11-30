using NetCord;
using NetCord.Services.ApplicationCommands;
using System.Text;
using Microsoft.Data.Sqlite;

namespace botbot;

public struct RegisteredUser
{
    required public ulong Id;
    public string name;
    public int points;
}

public static class PointManager
{
    private static string SelectQuery = @"
        SELECT Name,Points from Users
        WHERE Id = $id
    ";
    private static string TopQuery = @"
        SELECT * from Users LIMIT 5;
        ORDER BY Points
    ";

    private static async Task<RegisteredUser?> GetUser(ulong userId)
    {
        SqliteParameter[] param = { new SqliteParameter("$id", userId) };
        var result = await DatabaseManager.ExecuteReaderAsync(SelectQuery,param);
        if (result == null || result.Count != 1 || result[0].Length == 0 ) { return null; }
        return new RegisteredUser {Id = userId, name=(string) result[0][0], points = Convert.ToInt32(result[0][1])};
    }

    public static async Task<RegisteredUser> Register(ulong id, string name)
    {
        RegisteredUser registeredUser = new() {Id = id, name=name};
        await UpsertUser(registeredUser);
        return registeredUser;
    }

    public static async Task AddOrRegister(ulong id, string username)
    {
        Console.WriteLine(username);
        RegisteredUser? result = await GetUser(id);
        if (result.HasValue == false) {result = await Register(id,username);}

        RegisteredUser user = result.Value;
        user.name = username;
        user.points += 1;
        Console.WriteLine(user.points);
        _ = UpsertUser(user);
    }

    public static async Task AddOrRegister(User u) => await AddOrRegister(u.Id, u.GlobalName ?? u.Username);

    public static async Task<RegisteredUser[]> GetTopUsers()
    {
        var result = await DatabaseManager.ExecuteReaderAsync(TopQuery,null);
        RegisteredUser[] users = result.Select(a=>new RegisteredUser {Id = Convert.ToUInt64(a[0]), name = (string) a[1], points = Convert.ToInt32(a[2])}).ToArray();
        return users;
    }

    public static async Task Initialize()
    {
        // database is already initialized
        return;
    }

    public static async Task UpsertUser(RegisteredUser u) => await DatabaseManager.UpsertUser(u.Id, u.name, u.points);
}

[Module("Points")]
public class PointManagementModule : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("top", "top shufflers")]
    public async Task<string> Top()
    {
        RegisteredUser[] top = await PointManager.GetTopUsers(); // wubba lubba dub dub

        StringBuilder sb = new();
        sb.AppendLine("top shufflers:");
        
        for (int i = 0; i < top.Length; i++)
        {
            RegisteredUser v = top[i];
            sb.AppendLine($"{i}. {v.name} - {v.points}");
        }
        return sb.ToString();
    }
}