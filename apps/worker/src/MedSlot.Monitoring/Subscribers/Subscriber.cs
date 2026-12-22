namespace MedSlot.Monitoring.Subscribers;

public sealed record Subscriber(
    Guid Id,
    long TelegramChatId,
    string Cpf,
    DateOnly BirthDate,
    bool IsActive);
