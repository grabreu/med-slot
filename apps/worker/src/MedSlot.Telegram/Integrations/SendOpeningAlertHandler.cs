using Mediator;
using MedSlot.Monitoring.Contracts.Events;
using Microsoft.Extensions.Logging;

namespace MedSlot.Telegram.Integrations;

public sealed partial class SendOpeningAlertHandler(ITelegramSender sender, ILogger<SendOpeningAlertHandler> logger)
    : INotificationHandler<OpeningFoundEvent>
{
    private const string Text = "Abriu vaga de consulta médica! Entre no aplicativo para marcar.";

    public async ValueTask Handle(OpeningFoundEvent notification, CancellationToken cancellationToken)
    {
        await sender.SendAsync(notification.TelegramChatId, Text, cancellationToken);

        LogOpeningFound(notification.SubscriberId);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Opening found for {SubscriberId}")]
    private partial void LogOpeningFound(Guid subscriberId);
}

