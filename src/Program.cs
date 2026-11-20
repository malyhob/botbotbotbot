using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;

namespace botbot; // i have no name idea

internal class Program
{
    private static async Task Main(string[] args)
    {
        
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services
            .AddDiscordGateway()
            .AddApplicationCommands()
            .AddGatewayHandlers(typeof(Program).Assembly);
        
        var host = builder.Build();

        await DatabaseManager.SetupAsync();
        await ChannelManager.Initialize();
        await PointManager.Initialize();
        await PeakBoardHandler.Initialize(ulong.Parse(builder.Configuration["PeakChannel"] ?? "0"),int.Parse(builder.Configuration["MinimumReactions"] ?? "0"));
        
        host.AddModules(typeof(Program).Assembly);
        
        await host.RunAsync();
    }
}