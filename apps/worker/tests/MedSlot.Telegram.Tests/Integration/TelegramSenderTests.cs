using Microsoft.Extensions.Options;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace MedSlot.Telegram.Tests.Integration;

public class TelegramSenderTests
{
    [Fact]
    public async Task SendsTheMessageToTheChat()
    {
        using var server = WireMockServer.Start();

        server
            .Given(Request.Create().WithPath("/bot123456:test-token/sendMessage").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(200));

        using var httpClient = new HttpClient { BaseAddress = new Uri(server.Url!) };
        var options = Options.Create(new TelegramOptions { BotToken = "123456:test-token" });
        var sender = new TelegramSender(httpClient, options);

        await sender.SendAsync(123456789, "Test message", TestContext.Current.CancellationToken);

        var request = server.LogEntries.ShouldHaveSingleItem().RequestMessage!;
        request.Path.ShouldBe("/bot123456:test-token/sendMessage");
        request.Body!.ShouldContain("\"chat_id\":123456789");
        request.Body!.ShouldContain("\"text\":\"Test message\"");
    }
}
