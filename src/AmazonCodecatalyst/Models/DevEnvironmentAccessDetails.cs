using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record DevEnvironmentAccessDetails
{
    /// <summary>
    /// The URL used to send commands to and from the Dev Environment.
    /// </summary>
    [JsonPropertyName("streamUrl")]
    public required string StreamUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An encrypted token value that contains session and caller information used to authenticate the connection.
    /// </summary>
    [JsonPropertyName("tokenValue")]
    public required string TokenValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
