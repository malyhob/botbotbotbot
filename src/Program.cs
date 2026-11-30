using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Services.ApplicationCommands;

namespace botbot; // i have no name idea

// determine what module the class belongs to, to disable it if unwanted
[AttributeUsage(AttributeTargets.Class)]
public class ModuleAttribute(string name) : System.Attribute 
{
    public string Name {get;} = name;
}

internal class Program
{
    private static IEnumerable<Type> GetEnabledModules(Assembly assembly, IEnumerable<string> enabled)
    {
        var set = enabled.ToHashSet(StringComparer.OrdinalIgnoreCase);

        return assembly.GetTypes().Where(t =>
            !t.IsAbstract &&
            t.GetCustomAttribute<ModuleAttribute>() is { } attr &&
            set.Contains(attr.Name));
    }

    private static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        // enabled modules
        var enabledString = builder.Configuration.GetSection("Modules").Get<string[]>() ?? []; 
        var enabled = GetEnabledModules(typeof(Program).Assembly,enabledString);

        builder.Services
            .AddDiscordGateway()
            .AddApplicationCommands();

        // enable gateway handlers
        foreach (var type in enabled.Where(a=>typeof(IGatewayHandler).IsAssignableFrom(a)))
        {
            builder.Services.AddGatewayHandler(type);
        }
        
        var host = builder.Build();

        await DatabaseManager.SetupAsync(builder.Configuration["Database"] ?? "botbot.db");
        await ChannelManager.Initialize();
        await PeakBoardHandler.Initialize(ulong.Parse(builder.Configuration["PeakBoard:PeakChannel"] ?? "0"),int.Parse(builder.Configuration["PeakBoard:MinimumReactions"] ?? "0"));
        
        // i want this dead.
        // enable application commands
        foreach (var type in enabled.Where(a=>a.IsAssignableTo(typeof(ApplicationCommandModule<ApplicationCommandContext>))))
        {
            host.AddApplicationCommandModule(type);
        }
        
        
        await host.RunAsync();
    }
}