using System.Net;
using MedSlot.Monitoring.Schedule.Blumenau;
using Microsoft.Extensions.Options;
using Shouldly;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace MedSlot.Monitoring.Tests.Integration;

public class BlumenauSusScheduleTests
{
    [Fact]
    public async Task ReportsAnOpeningWhenThereIsAFreeTime()
    {
        using var server = WireMockServer.Start();

        server
            .Given(Request.Create().WithPath("/oauth/access_token").UsingPost())
            .RespondWith(Response.Create().WithBodyAsJson(new { access_token = "test-token" }));

        server
            .Given(Request.Create().WithPath("/oauth/userinfo").UsingGet())
            .RespondWith(Response.Create().WithBodyAsJson(new { ExternalId = "test-user" }));

        server
            .Given(Request.Create().WithPath("/rest/SelecaoHorarioAgendamento_Level_Detail").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200));

        server
            .Given(Request.Create().WithPath("/rest/SelecaoHorarioAgendamento_Level_Detail_Grid1").UsingGet())
            .RespondWith(Response.Create().WithBodyAsJson(new[]
            {
                new { Agendamentomobiledatahora = "2030-01-15T09:00:00" },
            }));

        using var httpClient = new HttpClient { BaseAddress = new Uri(server.Url!) };
        var options = Options.Create(new BlumenauSusOptions { ClientId = "test-client", EmailDomain = "example.test" });
        var schedule = new BlumenauSusSchedule(httpClient, options);

        var hasOpening = await schedule.HasOpeningAsync("00000000000", new DateOnly(2000, 1, 31), TestContext.Current.CancellationToken);

        hasOpening.ShouldBeTrue();

        var requests = server.LogEntries.Select(entry => entry.RequestMessage!).ToList();
        requests.Select(request => request.Path).ShouldBe(
        [
            "/oauth/access_token",
            "/oauth/userinfo",
            "/rest/SelecaoHorarioAgendamento_Level_Detail",
            "/rest/SelecaoHorarioAgendamento_Level_Detail_Grid1",
        ]);

        var login = WebUtility.UrlDecode(requests[0].Body!);
        login.ShouldContain("client_id=test-client");
        login.ShouldContain("username=00000000000");
        login.ShouldContain("31/01/2000");
        login.ShouldContain("00000000000@example.test");

        var userInfo = requests[1];
        userInfo.Headers!["Authorization"].ShouldContain("Bearer test-token");

        var screen = requests[2];
        screen.Headers!["Authorization"].ShouldContain("Bearer test-token");
        screen.Query!["Usuarioid"].ShouldContain("test-user");
        screen.Query!["Grupoid"].ShouldContain("417");

        var grid = requests[3];
        grid.Headers!["Authorization"].ShouldContain("Bearer test-token");
        grid.Query!["Usuarioid"].ShouldContain("test-user");
        grid.Query!["Grupoid"].ShouldContain("417");
    }

    [Fact]
    public async Task ReportsNoOpeningWhenThereIsNoFreeTime()
    {
        using var server = WireMockServer.Start();

        server
            .Given(Request.Create().WithPath("/oauth/access_token").UsingPost())
            .RespondWith(Response.Create().WithBodyAsJson(new { access_token = "test-token" }));

        server
            .Given(Request.Create().WithPath("/oauth/userinfo").UsingGet())
            .RespondWith(Response.Create().WithBodyAsJson(new { ExternalId = "test-user" }));

        server
            .Given(Request.Create().WithPath("/rest/SelecaoHorarioAgendamento_Level_Detail").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(200));

        server
            .Given(Request.Create().WithPath("/rest/SelecaoHorarioAgendamento_Level_Detail_Grid1").UsingGet())
            .RespondWith(Response.Create().WithBodyAsJson(new[]
            {
                new { Agendamentomobiledatahora = "0000-00-00T00:00:00" },
            }));

        using var httpClient = new HttpClient { BaseAddress = new Uri(server.Url!) };
        var options = Options.Create(new BlumenauSusOptions { ClientId = "test-client", EmailDomain = "example.test" });
        var schedule = new BlumenauSusSchedule(httpClient, options);

        var hasOpening = await schedule.HasOpeningAsync("00000000000", new DateOnly(2000, 1, 1), TestContext.Current.CancellationToken);

        hasOpening.ShouldBeFalse();
    }
}
