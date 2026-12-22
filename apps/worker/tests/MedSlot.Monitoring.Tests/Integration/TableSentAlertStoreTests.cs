using Azure.Data.Tables;
using MedSlot.Monitoring.SentAlerts;
using Shouldly;
using Testcontainers.Azurite;

namespace MedSlot.Monitoring.Tests.Integration;

public sealed class TableSentAlertStoreTests
{
    [Fact]
    public async Task RemembersASentAlertUntilItIsCleared()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var azurite = new AzuriteBuilder("mcr.microsoft.com/azure-storage/azurite:latest")
            .WithCommand("--skipApiVersionCheck")
            .Build();
        await azurite.StartAsync(cancellationToken);
        var table = new TableClient(azurite.GetConnectionString(), TableSentAlertStore.TableName);
        await table.CreateAsync(cancellationToken);
        var store = new TableSentAlertStore(table);
        var subscriberId = Guid.CreateVersion7();

        (await store.WasSentAsync(subscriberId, cancellationToken)).ShouldBeFalse();

        await store.MarkAsSentAsync(subscriberId, cancellationToken);

        (await store.WasSentAsync(subscriberId, cancellationToken)).ShouldBeTrue();
        (await store.WasSentAsync(Guid.CreateVersion7(), cancellationToken)).ShouldBeFalse();

        await store.ClearAsync(subscriberId, cancellationToken);

        (await store.WasSentAsync(subscriberId, cancellationToken)).ShouldBeFalse();
    }
}
