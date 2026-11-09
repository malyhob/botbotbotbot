using NetCord;
using NetCord.Services.ApplicationCommands;
using System.Reflection.Metadata;
using System.Text;

namespace botbot;

public struct RegisteredUser
{
    required public ulong Id;
    public string name;
    public int points;
}

public static class PointManager
{
    public static List<RegisteredUser> Registered = new List<RegisteredUser>();
    private const string OutputFile = "points.txt";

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

        SaveToFile();
    }
    public static void AddOrRegister(User u) => AddOrRegister(u.Id, u.GlobalName == null ? u.Username : u.GlobalName);

    public static RegisteredUser[] GetTopUsers()
    {
        var ar = Registered.OrderByDescending(a=>a.points).Take(Registered.Count<5?Registered.Count : 5);
        return ar.ToArray();
    }

    public static void ReadFile()
    {
        if (!File.Exists(OutputFile) || File.ReadAllText(OutputFile).Length < 1){return;}

        string[] text = File.ReadAllLines(OutputFile);
        foreach (string entry in text)
        {
            string[] e = entry.Split(" ");
            RegisteredUser user = new RegisteredUser() {Id = ulong.Parse(e[0]), name=e[1],points=int.Parse(e[2])};
            Registered.Add(user);
        }
    }

    public static void SaveToFile()
    {
        StringBuilder o = new StringBuilder();
        foreach(RegisteredUser user in Registered)
        {
            o.AppendLine($"{user.Id} {user.name} {user.points}");
        }
        File.WriteAllText(OutputFile,o.ToString());
    }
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