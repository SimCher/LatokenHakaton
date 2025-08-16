using Telegram.Bot;
using Telegram.Bot.Types;

namespace LatokenHakaton.Commands;

public class HelpCommand : ICommand
{
    public async Task ExecuteAsync(ITelegramBotClient botClient, Message message, CancellationToken token)
    {
        await botClient.SendTextMessageAsync(
            chatId: message.Chat.Id,
            text: $"/start - запустить бота \n" +
                  $"/price <ticker> - узнать новости о криптовалюте <ticker> \n" +
                  $"/help - помощь",
            cancellationToken: token);
    }
}