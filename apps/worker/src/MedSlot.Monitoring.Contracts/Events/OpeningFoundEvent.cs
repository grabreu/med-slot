using Mediator;

namespace MedSlot.Monitoring.Contracts.Events;

public sealed record OpeningFoundEvent(
    Guid SubscriberId,
    long TelegramChatId) : INotification;
