using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record CreateAccessTokenResponse
{
    /// <summary>
    /// The secret value of the personal access token.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The friendly name of the personal access token.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the personal access token expires, in coordinated universal time (UTC) timestamp format as specified in RFC 3339. If not specified, the default is one year from creation.
    /// </summary>
    [JsonPropertyName("expiresTime")]
    public required DateTimeOffset ExpiresTime { get; init; }

    /// <summary>
    /// The system-generated unique ID of the access token.
    /// </summary>
    [JsonPropertyName("accessTokenId")]
    public required string AccessTokenId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
