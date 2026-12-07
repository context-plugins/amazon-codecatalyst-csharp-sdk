using AmazonCodecatalyst.Core;
using AmazonCodecatalyst.Core.Authentication;
using AmazonCodecatalyst.Core.Authentication.ApiKey;

namespace AmazonCodecatalyst;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCodecatalystClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CODECATALYST_SIGV4"));
    }
}
