using Azure.Data.Tables;
using MedSlot.Monitoring.SentAlerts;
using Testcontainers.Azurite;

namespace MedSlot.Worker.Tests.Subcutaneous.TestSupport;

public sealed class AzuriteFixture : IAsyncLifetime
{
    private readonly AzuriteContainer _azurite = new AzuriteBuilder("mcr.microsoft.com/azure-storage/azurite:latest")
        .WithCommand("--skipApiVersionCheck")
        .Build();

    public string ConnectionString => _azurite.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _azurite.StartAsync();
        await new TableClient(ConnectionString, TableSentAlertStore.TableName).CreateAsync();
    }

    public ValueTask DisposeAsync() => _azurite.DisposeAsync();
}
