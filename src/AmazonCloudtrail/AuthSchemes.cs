using AmazonCloudtrail.Core;
using AmazonCloudtrail.Core.Authentication;
using AmazonCloudtrail.Core.Authentication.ApiKey;

namespace AmazonCloudtrail;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudtrailClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUDTRAIL_SIGV4"));
    }
}
