using Microsoft.Extensions.DependencyInjection;

namespace MedSlot.Telegram;

public static class TelegramModule
{
    public static IServiceCollection AddTelegramModule(this IServiceCollection services)
    {
        services
            .AddOptions<TelegramOptions>()
            .BindConfiguration(TelegramOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddHttpClient<ITelegramSender, TelegramSender>(client =>
                client.BaseAddress = new Uri("https://api.telegram.org/"))
            .RemoveAllLoggers();

        return services;
    }
}
