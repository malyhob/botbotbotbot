using NetCord.Services.ApplicationCommands;
using NetCord;

namespace botbot;

public class ChannelManagementModule : ApplicationCommandModule<ApplicationCommandContext>
{
    [SlashCommand("viber", "test command")]
    public string Viber()
    {
        return "vajber";
    }

    [SlashCommand("addchannel", "adds a channel name",DefaultGuildPermissions = Permissions.ManageChannels,
    Contexts = [InteractionContextType.Guild])]
    public string AddChannel(string channelName)
    {
        bool s = Global.AddChannel(channelName);
        return s ? $"added {channelName}" : $"channel {channelName} already exists";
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
    public string Shuffle()
    {
        string[] names = Global.channelIds.Select(i => Global.GetRandomName()).ToArray();

        foreach (var (name, channelId) in names.Zip(Global.channelIds))
        {
            if (Context.Guild == null){continue;}
            var channel = Context.Guild.GetChannelsAsync().Result.FirstOrDefault(c => c.Id == (ulong)channelId);
            if (channel == null){return "failed";}
            channel.ModifyAsync(properties => properties.Name = name).Wait();
        }

        return $"shuffled {names.Length} channels";
    }
}