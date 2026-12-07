using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record StartDevEnvironmentResponse
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    [JsonPropertyName("spaceName")]
    public required string SpaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    [JsonPropertyName("projectName")]
    public required string ProjectName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The system-generated unique ID of the Dev Environment.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the Dev Environment.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
