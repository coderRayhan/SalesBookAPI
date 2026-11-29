using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Infrastructure.Persistence.OptionsSetup;

public class SmsOptionsSetup(IConfiguration configuration) : IConfigureOptions<SmsOptions>
{
    public void Configure(SmsOptions options)
    {
        configuration.GetSection(SmsOptions.SmsSettings).Bind(options);
    }
}