using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Rest;

namespace botbot;

public static class PeakBoardHandler
{
    public static List<ulong> Posts = new();
    public static ulong PeakChannel = 0;
    public static int MinimumReactions = 0;

    public const string PostTable = "Peak";
    private const string PostQuery = "SELECT * from "+PostTable;

    public static async Task Initialize(ulong peakChannel, int minimum)
    {
        PeakChannel = peakChannel;
        MinimumReactions = minimum;

        Posts.Clear();
        var re = await DatabaseManager.ExecuteReaderAsync(PostQuery, null);
        Posts.AddRange(re.Select(static row => Convert.ToUInt64(row[0])));
    }

    public static async Task Add(ulong messageId)
    {
        Posts.Add(messageId);
        await DatabaseManager.Insert(PostTable,messageId);
    }
}

public class MessageReactionAddHandler(RestClient client) : IMessageReactionAddGatewayHandler
{
    public async ValueTask HandleAsync(MessageReactionAddEventArgs args)
    {
        var message = await client.GetMessageAsync(args.ChannelId,args.MessageId);
        if (message.Author.IsBot || PeakBoardHandler.PeakChannel == 0) return;

        var emoji = args.Emoji.Id is ulong id ? new ReactionEmojiProperties(args.Emoji.Name!, id) : new ReactionEmojiProperties(args.Emoji.Name!);
        var reactions = await message.GetReactionsAsync(emoji).ToArrayAsync();
        if (reactions.Length >= PeakBoardHandler.MinimumReactions && !PeakBoardHandler.Posts.Any(a=>a==args.MessageId))
        {
            // certified peak

            // convert the emoji to a string (IMPLEMENT .ToString() NETCORD WHAT ARE WE DOING)
            var stringEmoji = args.Emoji.Id is ulong eid ? (args.Emoji.Animated ? $"<a:{args.Emoji.Name}:{eid}>" : $"<:{args.Emoji.Name}:{eid}>") : emoji.Name!;

            await client.SendMessageAsync(PeakBoardHandler.PeakChannel, $"{stringEmoji} on <@{message.Author.Id}>'s message:");
            await client.SendMessageAsync(PeakBoardHandler.PeakChannel, 
                new MessageProperties().WithMessageReference(MessageReferenceProperties.Forward(args.ChannelId,args.MessageId))
            );
            await PeakBoardHandler.Add(args.MessageId);
        }
    }
}