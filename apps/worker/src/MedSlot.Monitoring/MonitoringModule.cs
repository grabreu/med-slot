using System.Text.Json;
using Azure.Data.Tables;
using Azure.Identity;
using MedSlot.Monitoring.Schedule;
using MedSlot.Monitoring.Schedule.Blumenau;
using MedSlot.Monitoring.SentAlerts;
using MedSlot.Monitoring.Subscribers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace MedSlot.Monitoring;

public static class MonitoringModule
{
    public static IServiceCollection AddMonitoringModule(this IServiceCollection services)
    {
        services.AddSubscribers();
        services.AddSus();
        services.AddSentAlerts();

        return services;
    }

    private static void AddSubscribers(this IServiceCollection services)
    {
        services
            .AddOptions<List<Subscriber>>()
            .Configure<IConfiguration>((subscribers, configuration) =>
            {
                var json = configuration["Subscribers"];

                if (!string.IsNullOrWhiteSpace(json))
                {
                    subscribers.AddRange(JsonSerializer.Deserialize<List<Subscriber>>(json) ?? []);
                }
            });
    }

    private static void AddSus(this IServiceCollection services)
    {
        services
            .AddOptions<BlumenauSusOptions>()
            .BindConfiguration(BlumenauSusOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddHttpClient<ISusSchedule, BlumenauSusSchedule>((sp, http) =>
            {
                var options = sp.GetRequiredService<IOptions<BlumenauSusOptions>>().Value;
                http.BaseAddress = new Uri(options.BaseUrl);
            })
            .ConfigurePrimaryHttpMessageHandler(_ => new HttpClientHandler { UseCookies = false })
            .AddStandardResilienceHandler(options =>
            {
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(30);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(90);
            });
    }

    private static void AddSentAlerts(this IServiceCollection services)
    {
        services.AddSingleton<ISentAlertStore>(sp =>
        {
            var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("Storage")!;

            var table = sp.GetRequiredService<IHostEnvironment>().IsDevelopment()
                ? new TableClient(connectionString, TableSentAlertStore.TableName)
                : new TableClient(new Uri(connectionString), TableSentAlertStore.TableName, new DefaultAzureCredential());

            return new TableSentAlertStore(table);
        });
    }
}
