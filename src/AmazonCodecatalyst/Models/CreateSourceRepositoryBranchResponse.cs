using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record CreateSourceRepositoryBranchResponse
{
    /// <summary>
    /// The Git reference name of the branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ref")]
    public string? Ref { get; init; }

    /// <summary>
    /// The name of the newly created branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The time the branch was last updated, in coordinated universal time (UTC) timestamp format as specified in RFC 3339.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTime")]
    public DateTimeOffset? LastUpdatedTime { get; init; }

    /// <summary>
    /// The commit ID of the tip of the newly created branch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headCommitId")]
    public string? HeadCommitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
