namespace Infrastructure.Persistence.OptionsSetup;

public class SmsOptions
{
    public const string SmsSettings = nameof(SmsSettings);
    public string username { get; set; }
    public string password { get; set; }
    public string apicode { get; set; }
    public string countrycode { get; set; }
    public string cli { get; set; }
    public string messagetype { get; set; }
    public string url { get; set; }
}