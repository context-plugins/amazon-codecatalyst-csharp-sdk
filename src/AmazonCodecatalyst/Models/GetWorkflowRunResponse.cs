using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record GetWorkflowRunResponse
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
    /// The ID of the workflow run.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the workflow.
    /// </summary>
    [JsonPropertyName("workflowId")]
    public required string WorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the workflow run.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Information about the reasons for the status of the workflow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReasons")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? StatusReasons
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    /// <summary>
    /// The date and time the workflow run began, in coordinated universal time (UTC) timestamp format as specified in RFC 3339
    /// </summary>
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The date and time the workflow run ended, in coordinated universal time (UTC) timestamp format as specified in RFC 3339.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The date and time the workflow run status was last updated, in coordinated universal time (UTC) timestamp format as specified in RFC 3339
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetWorkflowRunResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SpaceName.ValueEquals(other.SpaceName)
            && ProjectName.ValueEquals(other.ProjectName)
            && Id.ValueEquals(other.Id)
            && WorkflowId.ValueEquals(other.WorkflowId)
            && Status.ValueEquals(other.Status)
            && StatusReasons.ValueEquals(other.StatusReasons)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SpaceName);
        hash.AddValue(ProjectName);
        hash.AddValue(Id);
        hash.AddValue(WorkflowId);
        hash.AddValue(Status);
        hash.AddValue(StatusReasons);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
