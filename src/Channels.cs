using NetCord.Services.ApplicationCommands;
using NetCord;
using System.Text;

namespace botbot;

public static class ChannelManager
{
    public static List<string> channelNames = new List<string> { "fail", "fail" };
    public static List<long> channelIds = new List<long> {};
    public static Random Random = new Random();
    public static long LastShuffle {get; set;}

    public const string ChannelFile = "channels.txt";
    public const string IdFile = "ids.txt";
    
    public static void ReadFile()
    {
        if (File.Exists(ChannelFile) && File.ReadAllText(ChannelFile).Length > 0 )
        {
            channelNames = File.ReadAllText(ChannelFile).Split(Environment.NewLine).ToList();
            channelNames = channelNames.Where(name => !string.IsNullOrWhiteSpace(name)).ToList();
        }

        if (File.Exists(IdFile) && File.ReadAllText(IdFile).Length > 0)
        {
            string[] lines = File.ReadAllLines(IdFile);
            lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
            channelIds = lines.Select(long.Parse).ToList();
        }
    }

    public static bool AddChannel(string channelName)
    {
        if (!channelNames.Contains(channelName))
        {
            channelNames.Add(channelName);
            File.WriteAllLines(ChannelFile, channelNames);
            return true;
        }
        return false;
    }

    public static bool RemoveChannel(string channelName)
    {
        if (channelNames.Contains(channelName))
        {
            channelNames.Remove(channelName);
            File.WriteAllLines(ChannelFile, channelNames);
            return true;
        }
        return false;
    }

    public static string GetRandomName()
    {
        return channelNames[Random.Next(channelNames.Count)];
    }

    public static void AddId(long id)
    {
        channelIds.Add(id);
        File.WriteAllLines(IdFile, channelIds.Select(i => i.ToString()));
    }

    public static void RemoveId(long id)
    {
        channelIds.Remove(id);
        File.WriteAllLines(IdFile, channelIds.Select(i => i.ToString()));
    }
}

public class ChannelManagementModule : ApplicationCommandModule<ApplicationCommandContext>
{

    [SlashCommand("viber", "test command")]
    public string Viber()
    {
        return "vajber";
    }

    [SlashCommand("lschannel", "list channel names")]
    public string LsChannel()
    {
        StringBuilder sb = new StringBuilder();
        foreach (string name in ChannelManager.channelNames)
        {
            sb.Append(name+ ", ");
        }

        return "channels: " + sb.ToString();
    }

    [SlashCommand("addchannel", "adds a channel name",
    Contexts = [InteractionContextType.Guild])]
    public string AddChannel(string channelName)
    {
        if (string.IsNullOrWhiteSpace(channelName)) { return "channel name cannot be empty"; }
        channelName = channelName.Trim();
        channelName = channelName.Length <= 99 ? channelName : channelName.Substring(0, 99);
        bool s = ChannelManager.AddChannel(channelName);
        return s ? $"added {channelName}" : $"channel {channelName} already exists";
    }

    [SlashCommand("addchannels", "adds multiple channel names, split by /",
    Contexts = [InteractionContextType.Guild])]
    public string AddChannelGroup(string channelName)
    {
        string[] channelNames = channelName.Split('/');
        bool s = false;
        foreach (string name in channelNames)
        {
            if (string.IsNullOrWhiteSpace(name)) { continue; }
            string n = name.Trim();
            n = n.Length <= 99 ? n : n.Substring(0, 99);
            
            s = ChannelManager.AddChannel(n) || s;
        }
        return s ? $"success" : $"failed";
    }

    [SlashCommand("removechannel", "removes a channel name",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string RemoveChannel(string channelName)
    {
        bool s = ChannelManager.RemoveChannel(channelName);
        return s ? $"removed {channelName}" : $"channel {channelName} not found";
    }

    [SlashCommand("addid", "adds a channel to shuffle",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string AddId(string id)
    {
        ChannelManager.AddId(long.Parse(id));
        return $"added {id}";
    }

    [SlashCommand("removeid", "removes a channel from shuffle",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string RemoveId(string id)
    {
        ChannelManager.RemoveId(long.Parse(id));
        return $"removed {id}";
    }

    [SlashCommand("shuffle", "shuffle channel names")]
    public async Task<string> Shuffle()
    {
        long unix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long cooldown = ChannelManager.LastShuffle > 0 ? unix-ChannelManager.LastShuffle : 401;

        if (cooldown <= 400) { return $"wait {400-cooldown} seconds"; }
        ChannelManager.LastShuffle = unix;

        PointManager.AddOrRegister(Context.User); // add shuffle point

        string[] names = ChannelManager.channelIds.Select(i => ChannelManager.GetRandomName()).ToArray();
        if (Context.Guild == null){return "failed";}
        var channels = await Context.Guild.GetChannelsAsync();

        foreach (var (name, channelId) in names.Zip(ChannelManager.channelIds))
        {
            var channel = channels.FirstOrDefault(c => c.Id == (ulong)channelId);
            if (channel == null){return "failed";}
            await channel.ModifyAsync(properties => properties.Name = name);
        }

        return $"shuffled {names.Length} channels. +1 point";
    }
}