using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record GetSourceRepositoryResponse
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
    /// The name of the source repository.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the source repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The time the source repository was last updated, in coordinated universal time (UTC) timestamp format as specified in RFC 3339.
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    /// <summary>
    /// The time the source repository was created, in coordinated universal time (UTC) timestamp format as specified in RFC 3339.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
