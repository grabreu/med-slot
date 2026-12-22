namespace MedSlot.Telegram;

public interface ITelegramSender
{
    Task SendAsync(long chatId, string text, CancellationToken cancellationToken);
}
