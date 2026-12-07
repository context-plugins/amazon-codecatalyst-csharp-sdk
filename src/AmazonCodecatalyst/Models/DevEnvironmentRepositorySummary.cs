using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record DevEnvironmentRepositorySummary
{
    /// <summary>
    /// The name of the source repository.
    /// </summary>
    [JsonPropertyName("repositoryName")]
    public required string RepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the branch in a source repository cloned into the Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("branchName")]
    public string? BranchName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
