using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.AccessTokens;

/// <summary>
/// The inputs of the CreateAccessToken operation.
/// </summary>
public sealed record CreateAccessTokenRequest
{
    public V1AccessTokensRequest? Body { get; init; }
}
