using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record WorkflowSummary
{
    /// <summary>
    /// The system-generated unique ID of a workflow.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workflow.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the source repository where the workflow definition file is stored.
    /// </summary>
    [JsonPropertyName("sourceRepositoryName")]
    public required string SourceRepositoryName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the branch of the source repository where the workflow definition file is stored.
    /// </summary>
    [JsonPropertyName("sourceBranchName")]
    public required string SourceBranchName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("definition")]
    public required WorkflowDefinitionSummary Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time the workflow was created, in coordinated universal time (UTC) timestamp format as specified in RFC 3339
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// The date and time the workflow was last updated, in coordinated universal time (UTC) timestamp format as specified in RFC 3339
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    /// <summary>
    /// The run mode of the workflow.
    /// </summary>
    [JsonPropertyName("runMode")]
    public required string RunMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the workflow.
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
