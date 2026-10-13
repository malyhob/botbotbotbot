using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;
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

        host.AddSlashCommand("viber","test command",()=>"vajber");
        
        await host.RunAsync();
    }
}