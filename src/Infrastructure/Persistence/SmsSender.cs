using System.Net.Http.Json;
using System.Text.Json;
using Application.Common.Abstractions;
using Application.Common.Models;
using Infrastructure.Persistence.Model;
using Infrastructure.Persistence.OptionsSetup;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Persistence;

internal sealed class SmsProviderResponse
{
    public string? StatusCode { get; init; } // adjust types to match the provider
    public string? Message { get; init; }
}

public sealed class SmsSender(
    ILogger<SmsSender> log,
    IOptionsSnapshot<SmsOptions> smsOptions,
    HttpClient http)
    : ISmsSender
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);
    private readonly SmsOptions _smsOptions = smsOptions.Value;

    public async Task<SmsApiResponse> SendAsync(string phone, string message, CancellationToken ct)
    {
        var payload = new SmsRequest(
            _smsOptions.username,
            _smsOptions.password,
            _smsOptions.apicode,
            phone,
            _smsOptions.countrycode,
            _smsOptions.cli,
            _smsOptions.messagetype,
            message, "0", "1");

        using var response = await http.PostAsJsonAsync(_smsOptions.url, payload, JsonOpts, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            log.LogError("SMS provider returned {StatusCode} for {Phone}. Body: {Body}", (int)response.StatusCode,
                Mask(phone), message);
            response.EnsureSuccessStatusCode();
        }

        var result = string.IsNullOrWhiteSpace(body)
            ? null
            : JsonSerializer.Deserialize<SmsProviderResponse>(body, JsonOpts);

        log.LogInformation("Code {Code}", message);
        log.LogInformation("SMS sent to {Phone}, provider status {Status}",
            Mask(phone), result?.StatusCode);

        var res = string.IsNullOrWhiteSpace(body)
            ? null
            : JsonSerializer.Deserialize<SmsProviderResponse>(body, JsonOpts);

        log.LogInformation("SMS sent to {Phone}, provider status {Status}",
            Mask(phone), res?.StatusCode);


        return new SmsApiResponse
        {
            StatusCode = res?.StatusCode,
            Message = res?.Message
        };
    }

    private static string Mask(string phone)
    {
        return phone.Length <= 4 ? "****" : new string('*', phone.Length - 4) + phone[^4..];
    }
}