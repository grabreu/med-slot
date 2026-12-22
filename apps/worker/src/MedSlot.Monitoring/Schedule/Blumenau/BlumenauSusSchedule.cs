using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace MedSlot.Monitoring.Schedule.Blumenau;

public sealed class BlumenauSusSchedule(HttpClient client, IOptions<BlumenauSusOptions> options) : ISusSchedule
{
    private const string BrazilNationality = "010";
    private const string EmptyDatePrefix = "0000-00-00";
    private const int MedicalGroupId = 417;

    private readonly BlumenauSusOptions _options = options.Value;

    public async Task<bool> HasOpeningAsync(string cpf, DateOnly birthDate, CancellationToken cancellationToken)
    {
        var accessToken = await LoginAsync(cpf, birthDate, cancellationToken);
        var userId = await GetUserIdAsync(accessToken, cancellationToken);

        var query = $"?Usuarioid={Uri.EscapeDataString(userId)}&Grupoid={MedicalGroupId}&Tipoperiodoparm=0&gxid=8&fmt=json";
        await LoadScheduleScreenAsync(accessToken, query, cancellationToken);
        var items = await GetScheduleGridAsync(accessToken, query, cancellationToken);

        return items.Any(item => !item.Agendamentomobiledatahora!.StartsWith(EmptyDatePrefix, StringComparison.Ordinal));
    }

    private async Task<string> LoginAsync(string cpf, DateOnly birthDate, CancellationToken cancellationToken)
    {
        var additionalParameters = JsonSerializer.Serialize(new
        {
            AuthenticationTypeName = string.Empty,
            OTPStep = 0,
            Repository = string.Empty,
            UseTwoFactorAuthentication = false,
            Properties = new[]
            {
                new { Id = "Nacionalidade", Value = BrazilNationality },
                new { Id = "CPF", Value = cpf },
                new { Id = "DataNascimento", Value = birthDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) },
                new { Id = "Email", Value = $"{cpf}@{_options.EmailDomain}" },
            },
        });

        var form = new Dictionary<string, string>
        {
            ["client_id"] = _options.ClientId,
            ["grant_type"] = "custom",
            ["username"] = cpf,
            ["password"] = "a",
            ["scope"] = "FullControl",
            ["additional_parameters"] = additionalParameters,
        };

        using var content = new FormUrlEncodedContent(form);
        using var response = await client.PostAsync("oauth/access_token", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<AccessTokenResponse>(cancellationToken);

        return body?.AccessToken is { Length: > 0 } accessToken
            ? accessToken
            : throw new FormatException("The login response has no access token.");
    }

    private async Task<string> GetUserIdAsync(string accessToken, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "oauth/userinfo");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<UserInfoResponse>(cancellationToken);

        return body?.ExternalId is { Length: > 0 } userId
            ? userId
            : throw new FormatException("The user info response has no user id.");
    }

    private async Task LoadScheduleScreenAsync(string accessToken, string query, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"rest/SelecaoHorarioAgendamento_Level_Detail{query}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private async Task<List<ScheduleGridItem>> GetScheduleGridAsync(string accessToken, string query, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"rest/SelecaoHorarioAgendamento_Level_Detail_Grid1{query}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var items = await response.Content.ReadFromJsonAsync<List<ScheduleGridItem>>(cancellationToken);

        return items is { Count: > 0 } && items.All(item => !string.IsNullOrEmpty(item.Agendamentomobiledatahora))
            ? items
            : throw new FormatException("The schedule grid response has an unexpected shape.");
    }

    private sealed record AccessTokenResponse([property: JsonPropertyName("access_token")] string? AccessToken);
    private sealed record UserInfoResponse(string? ExternalId);
    private sealed record ScheduleGridItem(string? Agendamentomobiledatahora);
}
