using LatokenHakaton.Commands;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace LatokenHakaton;

public class Bot(ITelegramBotClient botClient, Dictionary<string, ICommand> commands)
{
    private async Task HandleUpdateAsync(ITelegramBotClient client, Update update, CancellationToken token)
    {
        if (update.Message is not { } message)
            return;

        var commandKey = message.Text.Split(' ')[0];
        
        if (commands.TryGetValue(commandKey, out var command))
        {
            await command.ExecuteAsync(client, message, token);
        }
        else
        {
            await botClient.SendTextMessageAsync(
                chatId: message.Chat.Id,
                text: "Не понимаю вас. Пожалуйста, используйте команды из списка команд!",
                cancellationToken: token);
        }
    }

    private Task HandleErrorAsync(ITelegramBotClient bot, Exception e, CancellationToken token)
    {
        Console.WriteLine($"Ошибка: {e.Message}");
        return Task.CompletedTask;
    }
    
    public void Start()
    {
        botClient.StartReceiving(HandleUpdateAsync, HandleErrorAsync);
    }
}