using Microsoft.Data.Sqlite;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Rest;

namespace botbot;

public static class PeakBoardHandler
{
    public static ulong PeakChannel = 0;
    public static int MinimumReactions = 0;

    public const string PostTable = "PeakBoard";
    private const string SelectQuery = "SELECT Sent from "+PostTable+" WHERE Message = $msg";

    public static async Task Initialize(ulong peakChannel, int minimum)
    {
        PeakChannel = peakChannel;
        MinimumReactions = minimum;
    }

    public static async Task UpdateAsync(ulong messageId,ulong sentMessageId, int reactions)
    {
        await DatabaseManager.UpsertPeak(messageId,sentMessageId,reactions);
    }

    public static async Task<object> GetAsync(ulong messageId)
    {

        return await DatabaseManager.ExecuteScalarAsync(SelectQuery,[new SqliteParameter("$msg",messageId)]) ?? 0;
    }
}

[Module("PeakBoard")]
public class MessageReactionAddHandler(RestClient client) : IMessageReactionAddGatewayHandler
{
    public async ValueTask HandleAsync(MessageReactionAddEventArgs args)
    {
        var message = await client.GetMessageAsync(args.ChannelId,args.MessageId);
        if (message.Author.IsBot || PeakBoardHandler.PeakChannel == 0) return;

        var emoji = args.Emoji.Id is ulong id ? new ReactionEmojiProperties(args.Emoji.Name!, id) : new ReactionEmojiProperties(args.Emoji.Name!);
        var reactions = await message.GetReactionsAsync(emoji).ToArrayAsync();
        if (reactions.Length < PeakBoardHandler.MinimumReactions) { return; }

        ulong sentMessageId = Convert.ToUInt64(await PeakBoardHandler.GetAsync(args.MessageId));
        Console.WriteLine(sentMessageId);

        // convert the emoji to a string (IMPLEMENT .ToString() NETCORD WHAT ARE WE DOING)
        var stringEmoji = args.Emoji.Id is ulong eid ? (args.Emoji.Animated ? $"<a:{args.Emoji.Name}:{eid}>" : $"<:{args.Emoji.Name}:{eid}>") : emoji.Name!;

        var msg = $"{reactions.Length} {stringEmoji} on <@{message.Author.Id}>'s message:";

        // send new if it doesn't exist
        if (sentMessageId == 0)
        {
            sentMessageId = (await client.SendMessageAsync(PeakBoardHandler.PeakChannel,msg)).Id;
            await client.SendMessageAsync(PeakBoardHandler.PeakChannel, 
                new MessageProperties().WithMessageReference(MessageReferenceProperties.Forward(args.ChannelId,args.MessageId))
            );
        } else
        {
            await client.ModifyMessageAsync(PeakBoardHandler.PeakChannel, sentMessageId, message => message.Content = msg);
        }
        await PeakBoardHandler.UpdateAsync(args.MessageId, sentMessageId, reactions.Length);
    }
}