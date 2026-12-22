using System.Text.Json;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.Subscribers;
using MedSlot.Telegram;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace MedSlot.Worker.Tests.Subcutaneous.TestSupport;

public static class WorkerHost
{
    public static IHost Create(AzuriteFixture azurite, Subscriber subscriber, ISusSchedule schedule, ITelegramSender sender)
    {
        var builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = Environments.Development });

        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Subscribers"] = JsonSerializer.Serialize(new[] { subscriber }),
            ["ConnectionStrings:Storage"] = azurite.ConnectionString,
        });

        builder.Services.AddLogging();
        builder.Services.AddWorker();

        builder.Services.RemoveAll<ISusSchedule>();
        builder.Services.AddSingleton(schedule);
        builder.Services.RemoveAll<ITelegramSender>();
        builder.Services.AddSingleton(sender);

        return builder.Build();
    }
}
