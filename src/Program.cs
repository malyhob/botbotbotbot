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
            .AddApplicationCommands();
        
        var host = builder.Build();

        await DatabaseManager.SetupAsync();
        await ChannelManager.ReadFile();
        await PointManager.ReadFile();
        
        host.AddModules(typeof(Program).Assembly);
        
        await host.RunAsync();
    }
}