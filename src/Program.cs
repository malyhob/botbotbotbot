using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Hosting.Services.Commands;
using NetCord.Rest.RateLimits;

namespace botbot; // i have no name idea

public static class Global
{
    public static List<string> channelNames = new List<string> { "fail", "fail" };
    public static List<long> channelIds = new List<long> {};
    public static Random Random = new Random();
    public static long LastShuffle {get; set;}
    
    public static void ReadFile()
    {
        if (File.Exists("channels.txt") && File.ReadAllText("channels.txt").Length > 0 )
        {
            channelNames = File.ReadAllText("channels.txt").Split(Environment.NewLine).ToList();
            channelNames = channelNames.Where(name => !string.IsNullOrWhiteSpace(name)).ToList();
        }

        if (File.Exists("ids.txt") && File.ReadAllText("ids.txt").Length > 0)
        {
            string[] lines = File.ReadAllLines("ids.txt");
            lines = lines.Where(line => !string.IsNullOrWhiteSpace(line)).ToArray();
            channelIds = lines.Select(long.Parse).ToList();
        }
    }

    public static bool AddChannel(string channelName)
    {
        if (!channelNames.Contains(channelName))
        {
            channelNames.Add(channelName);
            File.WriteAllLines("channels.txt", channelNames);
            return true;
        }
        return false;
    }

    public static bool RemoveChannel(string channelName)
    {
        if (channelNames.Contains(channelName))
        {
            channelNames.Remove(channelName);
            File.WriteAllLines("channels.txt", channelNames);
            return true;
        }
        return false;
    }

    public static string GetRandomName()
    {
        return channelNames[Random.Next(channelNames.Count)];
    }

    public static void AddId(long id)
    {
        channelIds.Add(id);
        File.WriteAllLines("ids.txt", channelIds.Select(i => i.ToString()));
    }

    public static void RemoveId(long id)
    {
        channelIds.Remove(id);
        File.WriteAllLines("ids.txt", channelIds.Select(i => i.ToString()));
    }
}

internal class Program
{
    private static async Task Main(string[] args)
    {
        
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services
            .AddDiscordGateway()
            .AddApplicationCommands();
        
        var host = builder.Build();

        Global.ReadFile();

        host.AddModules(typeof(Program).Assembly);
        
        await host.RunAsync();
    }
}