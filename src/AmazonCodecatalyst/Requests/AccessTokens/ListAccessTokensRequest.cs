using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.AccessTokens;

/// <summary>
/// The inputs of the ListAccessTokens operation.
/// </summary>
public sealed record ListAccessTokensRequest
{
    public V1AccessTokensRequestListAccessTokens? Body { get; init; }
}
