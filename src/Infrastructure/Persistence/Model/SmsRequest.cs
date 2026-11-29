using System.Text.Json.Serialization;

namespace Infrastructure.Persistence.Model;

internal sealed record SmsRequest(
    [property: JsonPropertyName("username")]
    string Username,
    [property: JsonPropertyName("password")]
    string Password,
    [property: JsonPropertyName("apicode")]
    string ApiCode,
    [property: JsonPropertyName("msisdn")] string Msisdn,
    [property: JsonPropertyName("countrycode")]
    string CountryCode,
    [property: JsonPropertyName("cli")] string Cli,
    [property: JsonPropertyName("messagetype")]
    string MessageType,
    [property: JsonPropertyName("message")]
    string Message,
    [property: JsonPropertyName("messageid")]
    string MessageId = "0",
    [property: JsonPropertyName("nonmasking")]
    string NonMasking = "0");