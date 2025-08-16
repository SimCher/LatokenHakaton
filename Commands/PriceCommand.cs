using LatokenHakaton.Clients;
using LatokenHakaton.Services;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace LatokenHakaton.Commands;

public class PriceCommand(
    ICryptoPriceService cryptoPriceService,
    INewsApiClient newsApiClient,
    IAiApiClient aiApiClient)
    : ICommand
{
    public async Task ExecuteAsync(ITelegramBotClient botClient, Message message, CancellationToken token)
    {
        var parts = message.Text.Split(' ');
        
        if (parts.Length < 2)
        {
            await botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "Пожалуйста, укажите название криптовалюты. Например: /price bitcoin",
                cancellationToken: token
            );
            return;
        }

        var ticker = parts[1].ToLower();
        try
        {
            await botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "Ищу информацию! Подождите несколько секунд...",
                cancellationToken: token
            );
            var priceChange = await cryptoPriceService.GetPriceChangeAsync(ticker);
            
            var news = await newsApiClient.GetNewsAsync(ticker);

            if (string.IsNullOrEmpty(news))
            {
                await botClient.SendTextMessageAsync(
                    chatId: message.Chat.Id,
                    text: "Не удалось обратиться к новостному центру.",
                    cancellationToken: token);
                return;
            }

            var answer = await aiApiClient.AnalyzeNewsAsync(ticker, news);
            var response =
                $"Текущая цена {ticker.ToUpper()}: {priceChange[0]}\n" +
                $"Цена {ticker.ToUpper()} 7 дней назад: {priceChange[1]}\n" +
                $"Изменение на {priceChange[2]}%\n\n" +
                $"Причины:\n{answer}";

            await botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: response,
                cancellationToken: token
            );
        }
        catch (Exception e)
        {
            await botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: $"Произошла ошибка: {e.Message}",
                cancellationToken: token
            );
        }
        
        
    }
}