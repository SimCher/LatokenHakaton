using Telegram.Bot;
using Telegram.Bot.Types;

namespace LatokenHakaton.Commands;

/// <summary>
/// Интерфейс команды пользователя для Telegram-бота
/// </summary>
public interface ICommand
{
    Task ExecuteAsync(ITelegramBotClient botClient, Message message, CancellationToken token);
}