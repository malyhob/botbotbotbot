using NetCord;
using NetCord.Services.ApplicationCommands;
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

    public static int Register(ulong id, string name)
    {
        RegisteredUser registeredUser = new RegisteredUser() {Id = id, name=name};
        Registered.Add(registeredUser);
        return Registered.Count-1;
    }

    public static void AddOrRegister(ulong id, string username)
    {
        int index = Registered.FindIndex(a=>a.Id==id);
        if (index < 0) {index = Register(id,username);}

        RegisteredUser u = Registered[index];
        u.points++;
        Registered[index] = u;
    }
    public static void AddOrRegister(User u)=>AddOrRegister(u.Id,u.Username);

    public static RegisteredUser[] GetTopUsers()
    {
        var ar = Registered.OrderByDescending(a=>a.points).Take(Registered.Count<5?Registered.Count : 5);
        return ar.ToArray();
    }
}

public class PointManagementModule : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("top", "top shufflers")]
    public string Top()
    {
        RegisteredUser[] top = PointManager.GetTopUsers();

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Top shufflers:");
        
        for (int i = 0; i < top.Length; i++)
        {
            RegisteredUser v = top[i];
            sb.AppendLine($"{i}. {v.name} - {v.points}");
        }
        return sb.ToString();
    }
}