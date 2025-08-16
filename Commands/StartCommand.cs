using Telegram.Bot;
using Telegram.Bot.Types;

namespace LatokenHakaton.Commands;

public class StartCommand : ICommand
{
    public async Task ExecuteAsync(ITelegramBotClient botClient, Message message, CancellationToken token)
    {
        await botClient.SendTextMessageAsync(
            chatId: message.Chat.Id,
            text: $"Привет! Я Telegram-бот от Latoken\n" +
                  $"С моей помощью ты сможешь узнать о новостях, " +
                  $"касающихся изменения стоимости криптовалют! \n" +
                  $"Используй команду /price <ticker>, чтобы узнать цену " +
                  $"криптовалюты. Например: /price bitcoin. \n" +
                  $"Если нужна помощь, используйте команду /help.",
            cancellationToken: token);
    }
}