using NetCord;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;
using System.Net.Http.Json;

namespace botbot;

public static class Misc
{
    public static string server_url = "";
    public static string image_url = "";

    public record StatusResponse(string name, int players, string[] tags, string map, int round_id, int soft_max_players, bool panic_bunker, int run_level, string preset, string round_start_time);

    public static void Initialize(string server, string image)
    {
        server_url = server;
        image_url = image;
    }
}


[Module("Misc")]
public class MiscModule : ApplicationCommandModule<ApplicationCommandContext>
{
    private static readonly HttpClient client = new HttpClient();

    [SlashCommand("viber", "test command")]
    public string Viber()
    {
        return "vajber";
    }

    [SlashCommand("status", "ping a space station 14 server")]
    public async Task<InteractionMessageProperties> Status()
    {
        var re = await client.GetFromJsonAsync<Misc.StatusResponse>(Misc.server_url);
        if (re == null) {return new InteractionMessageProperties().AddEmbeds(new EmbedProperties().WithTitle("oops"));}

        DateTimeOffset start = DateTimeOffset.Parse(re.round_start_time);
        
        var embed = new EmbedProperties()
            .WithTitle("Round #"+re.round_id+" on "+re.map)
            .WithDescription(re.name+": "+re.players+" players ("+re.soft_max_players+" max)")
            .AddFields(
                new EmbedFieldProperties()
                .WithName("Preset")
                .WithValue(re.preset),
                new EmbedFieldProperties()
                .WithName("Started")
                .WithValue($"<t:{start.ToUnixTimeSeconds()}:R>"),
                new EmbedFieldProperties()
                .WithName("Panic Bunker")
                .WithValue(re.panic_bunker ? "on" : "off")
            )
            .WithTimestamp(DateTimeOffset.Parse(re.round_start_time))
            .WithImage(
                new EmbedImageProperties(Misc.image_url)
            );


        return new InteractionMessageProperties().AddEmbeds(embed);
    }
}