using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record DevEnvironmentSessionConfiguration
{
    /// <summary>
    /// The type of the session.
    /// </summary>
    [JsonPropertyName("sessionType")]
    public required string SessionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executeCommandSessionConfiguration")]
    public ExecuteCommandSessionConfiguration? ExecuteCommandSessionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
