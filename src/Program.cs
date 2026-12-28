using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Services.ApplicationCommands;

namespace botbot;

// to disable it if unwanted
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

        // enable gateway handlers, module system
        foreach (var type in enabled.Where(a=>typeof(IGatewayHandler).IsAssignableFrom(a)))
        {
            builder.Services.AddGatewayHandler(type);
        }
        
        var host = builder.Build();
        await DatabaseManager.SetupAsync(builder.Configuration["Database"] ?? "botbot.db");

        if (enabledString.Contains("Channels")) await ChannelManager.Initialize();
        if (enabledString.Contains("PeakBoard")) await PeakBoardHandler.Initialize(ulong.Parse(builder.Configuration["PeakBoard:PeakChannel"] ?? "0"),int.Parse(builder.Configuration["PeakBoard:MinimumReactions"] ?? "0"));
        if (enabledString.Contains("Misc")) Misc.Initialize(builder.Configuration["Misc:ServerUrl"] ?? "",builder.Configuration["Misc:EmbedImageUrl"] ?? "");
        
        // i want this dead.
        // enable application commands, module system
        foreach (var type in enabled.Where(a=>a.IsAssignableTo(typeof(ApplicationCommandModule<ApplicationCommandContext>))))
        {
            host.AddApplicationCommandModule(type);
        }
        
        
        await host.RunAsync();
    }
}