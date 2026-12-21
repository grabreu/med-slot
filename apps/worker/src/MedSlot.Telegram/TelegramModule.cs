using Microsoft.Extensions.DependencyInjection;

namespace MedSlot.Telegram;

public static class TelegramModule
{
    public static IServiceCollection AddTelegramModule(this IServiceCollection services)
    {
        return services;
    }
}
