using McpServer.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace McpServerTest;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("MCP Server Test");

        // Setup DI
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("/Users/work/projects/mcp-poc/McpServer/appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();
        
        var services = new ServiceCollection();
        services.AddHttpClient();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<MonkeyService>();
        services.AddSingleton<TicketsService>();
        var serviceProvider = services.BuildServiceProvider();

        // Get Service
        var monkeyService = serviceProvider.GetRequiredService<MonkeyService>();
        var ticketsService = serviceProvider.GetRequiredService<TicketsService>();

        var tickets = await ticketsService.GetDetailedTickets(Guid.Parse("edaf951c-ec50-4fc6-b4f5-c5247f12dee0"));
        
        Console.WriteLine(JsonSerializer.Serialize(tickets, new JsonSerializerOptions() { WriteIndented = true }));
    }
}
