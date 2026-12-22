using MedSlot.Monitoring;
using MedSlot.Telegram;

namespace MedSlot.Worker;

public static class DependencyInjection
{
    public static IServiceCollection AddWorker(this IServiceCollection services)
    {
        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });

        services.AddMonitoringModule();
        services.AddTelegramModule();

        return services;
    }
}
