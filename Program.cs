using LatokenHakaton.Services;
using LatokenHakaton.Clients;
using LatokenHakaton.Commands;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;

#pragma warning disable CS8604 // Possible null reference argument.

namespace LatokenHakaton;

public class Program
{
    static void Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        var serviceProvider = new ServiceCollection()
            .AddHttpClient()
            
            .AddSingleton<ICryptoApiClient, CryptoApiClient>(sp =>
                new CryptoApiClient(sp.GetService<HttpClient>(), configuration["ApiUrls:CoinApi"]))
            
            .AddSingleton<INewsApiClient, NewsApiClient>(sp => new NewsApiClient(
                sp.GetService<HttpClient>(),
                configuration["ApiUrls:NewsApi"],
                configuration["ApiKeys:NewsApi"]
                ))
            
            .AddSingleton<IAiApiClient, AiApiClient>(sp => 
                new AiApiClient(
                    sp.GetService<HttpClient>(),
                    configuration["ApiKeys:Mistral"],
                    configuration["ApiUrls:Mistral"]
                    ))
            
            .AddSingleton<ICryptoPriceService, CryptoPriceService>()
            
            .AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(configuration["ApiKeys:Telegram"]))
            
            .AddSingleton<StartCommand>()
            
            .AddSingleton<PriceCommand>(serviceProvider =>
            {
                var cryptoPriceService = serviceProvider.GetRequiredService<ICryptoPriceService>();
                var newsApiClient = serviceProvider.GetRequiredService<INewsApiClient>();
                var aiApiClient = serviceProvider.GetRequiredService<IAiApiClient>();
                return new PriceCommand(cryptoPriceService, newsApiClient, aiApiClient);
            })
            
            .AddSingleton<HelpCommand>()
            
            .AddSingleton<Bot>()
            
            .BuildServiceProvider();

        var commands = new Dictionary<string, ICommand>
        {
            {"/start", serviceProvider.GetService<StartCommand>()},
            {"/price", serviceProvider.GetService<PriceCommand>()},
            {"/help", serviceProvider.GetService<HelpCommand>()}
        };

        var bot = new Bot(serviceProvider.GetService<ITelegramBotClient>(), commands);
        bot.Start();

        Console.WriteLine("Бот запущен...");
        Console.ReadLine();
    }
}