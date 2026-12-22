using Azure.Data.Tables;

namespace MedSlot.Monitoring.SentAlerts;

public sealed class TableSentAlertStore(TableClient table) : ISentAlertStore
{
    public const string TableName = "sentalerts";

    private const string Medical = "medical";

    public async Task<bool> WasSentAsync(Guid subscriberId, CancellationToken cancellationToken)
    {
        var entity = await table.GetEntityIfExistsAsync<TableEntity>(subscriberId.ToString(), Medical, cancellationToken: cancellationToken);

        return entity.HasValue;
    }

    public async Task MarkAsSentAsync(Guid subscriberId, CancellationToken cancellationToken)
    {
        await table.UpsertEntityAsync(new TableEntity(subscriberId.ToString(), Medical), cancellationToken: cancellationToken);
    }

    public async Task ClearAsync(Guid subscriberId, CancellationToken cancellationToken)
    {
        await table.DeleteEntityAsync(subscriberId.ToString(), Medical, cancellationToken: cancellationToken);
    }
}
