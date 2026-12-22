namespace MedSlot.Monitoring.SentAlerts;

public interface ISentAlertStore
{
    Task<bool> WasSentAsync(Guid subscriberId, CancellationToken cancellationToken);

    Task MarkAsSentAsync(Guid subscriberId, CancellationToken cancellationToken);

    Task ClearAsync(Guid subscriberId, CancellationToken cancellationToken);
}
