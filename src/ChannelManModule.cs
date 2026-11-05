using NetCord.Services.ApplicationCommands;
using NetCord;
using System.Text;

namespace botbot;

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
        foreach (string name in Global.channelNames)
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
        bool s = Global.AddChannel(channelName);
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
            
            s = Global.AddChannel(n) || s;
        }
        return s ? $"success" : $"failed";
    }

    [SlashCommand("removechannel", "removes a channel name",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string RemoveChannel(string channelName)
    {
        bool s = Global.RemoveChannel(channelName);
        return s ? $"removed {channelName}" : $"channel {channelName} not found";
    }

    [SlashCommand("addid", "adds a channel to shuffle",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string AddId(string id)
    {
        Global.AddId(long.Parse(id));
        return $"added {id}";
    }

    [SlashCommand("removeid", "removes a channel from shuffle",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string RemoveId(string id)
    {
        Global.RemoveId(long.Parse(id));
        return $"removed {id}";
    }

    [SlashCommand("shuffle", "shuffle channel names")]
    public async Task<string> Shuffle()
    {
        long unix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long cooldown = Global.LastShuffle > 0 ? unix-Global.LastShuffle : 401;

        if (cooldown <= 400) { return $"wait {400-cooldown} seconds"; }
        Global.LastShuffle = unix;

        string[] names = Global.channelIds.Select(i => Global.GetRandomName()).ToArray();
        if (Context.Guild == null){return "failed";}
        var channels = await Context.Guild.GetChannelsAsync();

        foreach (var (name, channelId) in names.Zip(Global.channelIds))
        {
            var channel = channels.FirstOrDefault(c => c.Id == (ulong)channelId);
            if (channel == null){return "failed";}
            await channel.ModifyAsync(properties => properties.Name = name);
        }

        return $"shuffled {names.Length} channels";
    }
}