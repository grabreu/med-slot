using System.Text.Json;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.Subscribers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedSlot.Monitoring;

public static class MonitoringModule
{
    public static IServiceCollection AddMonitoringModule(this IServiceCollection services)
    {
        services.AddSubscribers();
        services.AddSingleton<ISusSchedule, FakeSusSchedule>();

        return services;
    }

    private static void AddSubscribers(this IServiceCollection services)
    {
        services.AddOptions<List<Subscriber>>()
            .Configure<IConfiguration>((subscribers, configuration) =>
            {
                var json = configuration["Subscribers"];

                if (!string.IsNullOrWhiteSpace(json))
                {
                    subscribers.AddRange(JsonSerializer.Deserialize<List<Subscriber>>(json) ?? []);
                }
            });
    }
}
