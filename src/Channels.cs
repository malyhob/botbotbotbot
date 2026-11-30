using NetCord.Services.ApplicationCommands;
using NetCord;
using System.Text;
using Microsoft.Data.Sqlite;

namespace botbot;

public static class ChannelManager
{
    public static List<string> channelNames = new List<string>(); // todo: use SQL
    public static List<long> channelIds = new List<long> {}; // todo: use SQL
    public static Random Random = new Random();
    public static long LastShuffle {get; set;}

    private const string ChannelTable = "Channels";
    private const string IdTable = "Ids";
    private const string ChannelQuery = "SELECT * from "+ChannelTable;
    private const string IdQuery = "SELECT * from "+IdTable;
    
    public static async Task Initialize()
    {
        var re = await DatabaseManager.ExecuteReaderAsync(ChannelQuery, null);
        channelNames.AddRange(re.Select(row => Convert.ToString(row[0])!).Where(s => !string.IsNullOrEmpty(s))!);

        var re2 = await DatabaseManager.ExecuteReaderAsync(IdQuery, null);
        channelIds.AddRange(re2.Select(static row => Convert.ToInt64(row[0])));
    }

    public static async Task<bool> AddChannel(string channelName)
    {
        if (!channelNames.Contains(channelName))
        {
            channelNames.Add(channelName);
            await DatabaseManager.Insert(ChannelTable,channelName);
            return true;
        }
        return false;
    }

    public static async Task<bool> RemoveChannel(string channelName)
    {
        if (channelNames.Contains(channelName))
        {
            channelNames.Remove(channelName);
            await DatabaseManager.Delete(ChannelTable,channelName);
            return true;
        }
        return false;
    }

    public static string GetRandomName()
    {
        return channelNames[Random.Next(channelNames.Count)];
    }
    public static async Task AddId(long id)
    {
        channelIds.Add(id);
        await DatabaseManager.Insert(IdTable,id);
    }

    public static async Task RemoveId(long id)
    {
        channelIds.Remove(id);
        await DatabaseManager.Delete(IdTable,id);
    }
}

[Module("Channels")]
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
    public async Task<string> AddChannel(string channelName)
    {
        if (string.IsNullOrWhiteSpace(channelName)) { return "channel name cannot be empty"; }
        channelName = channelName.Trim();
        channelName = channelName.Length <= 99 ? channelName : channelName.Substring(0, 99);
        bool s = await ChannelManager.AddChannel(channelName);
        return s ? $"added {channelName}" : $"channel {channelName} already exists";
    }

    [SlashCommand("addchannels", "adds multiple channel names, split by /",
    Contexts = [InteractionContextType.Guild])]
    public async Task<string> AddChannelGroup(string channelName)
    {
        string[] channelNames = channelName.Split('/');
        bool s = false;
        foreach (string name in channelNames)
        {
            if (string.IsNullOrWhiteSpace(name)) { continue; }
            string n = name.Trim();
            n = n.Length <= 99 ? n : n.Substring(0, 99);
            
            s = await ChannelManager.AddChannel(n) || s;
        }
        return s ? $"success" : $"failed";
    }

    [SlashCommand("removechannel", "removes a channel name",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public async Task<string> RemoveChannel(string channelName)
    {
        bool s = await ChannelManager.RemoveChannel(channelName);
        return s ? $"removed {channelName}" : $"channel {channelName} not found";
    }

    [SlashCommand("addid", "adds a channel to shuffle",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public async Task<string> AddId(string id)
    {
        await ChannelManager.AddId(long.Parse(id));
        return $"added {id}";
    }

    [SlashCommand("removeid", "removes a channel from shuffle",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public async Task<string> RemoveId(string id)
    {
        await ChannelManager.RemoveId(long.Parse(id));
        return $"removed {id}";
    }

    [SlashCommand("shuffle", "shuffle channel names")]
    public async Task<string> Shuffle()
    {
        long unix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long cooldown = ChannelManager.LastShuffle > 0 ? unix-ChannelManager.LastShuffle : 401;

        if (cooldown <= 400) { return $"wait {400-cooldown} seconds"; }
        ChannelManager.LastShuffle = unix;

        await PointManager.AddOrRegister(Context.User); // add shuffle point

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