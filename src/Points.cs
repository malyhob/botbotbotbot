using NetCord;
using NetCord.Services.ApplicationCommands;
using System.Text;
using Microsoft.Data.Sqlite;
using NetCord.Rest;
using System.ComponentModel;

namespace botbot;

public struct RegisteredUser
{
    required public ulong Id;
    public string name;
    public int points;
}

public static class PointManager
{
    // todo: migrate completely to SQL
    public static List<RegisteredUser> Registered = new List<RegisteredUser>();
    private static string UserQuery = @"
        SELECT * from Users
    ";

    public static int Register(ulong id, string name)
    {
        RegisteredUser registeredUser = new() {Id = id, name=name};
        Registered.Add(registeredUser);
        return Registered.Count-1;
    }

    public static void AddOrRegister(ulong id, string username)
    {
        int index = Registered.FindIndex(a=>a.Id==id);
        if (index < 0) {index = Register(id,username);}

        RegisteredUser u = Registered[index];
        u.name = username; // if someone changes their name. there are better ways probably
        u.points++;
        Registered[index] = u;

        _ = SaveToFile(u);
    }
    public static void AddOrRegister(User u) => AddOrRegister(u.Id, u.GlobalName == null ? u.Username : u.GlobalName);

    public static RegisteredUser[] GetTopUsers()
    {
        var ar = Registered.OrderByDescending(a=>a.points).Take(Registered.Count<5?Registered.Count : 5);
        return ar.ToArray();
    }

    public static async Task Initialize()
    {
        var re = await DatabaseManager.ExecuteReaderAsync(UserQuery,null);
        foreach (object[] v in re)
        {
            Registered.Add(new RegisteredUser 
            { 
                Id = Convert.ToUInt64(v[0]),
                name = v[1] is DBNull ? "": (string)v[1], 
                points = Convert.ToInt32(v[2]) 
            });
        }
    }

    public static async Task SaveToFile(RegisteredUser u) => await DatabaseManager.UpsertUser(u.Id, u.name, u.points);
}

public class PointManagementModule : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("top", "top shufflers")]
    public string Top()
    {
        RegisteredUser[] top = PointManager.GetTopUsers();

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