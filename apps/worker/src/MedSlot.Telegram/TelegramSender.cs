using Microsoft.Extensions.Options;

namespace MedSlot.Telegram;

public sealed class TelegramSender(HttpClient client, IOptions<TelegramOptions> options) : ITelegramSender
{
    private readonly TelegramOptions _options = options.Value;

    public async Task SendAsync(long chatId, string text, CancellationToken cancellationToken)
    {
        // The leading "./" keeps the ':' in the token from being read as a URI scheme.
        using var response = await client.PostAsJsonAsync(
            $"./bot{_options.BotToken}/sendMessage",
            new { chat_id = chatId, text },
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}
