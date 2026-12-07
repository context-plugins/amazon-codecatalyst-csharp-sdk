using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record DevEnvironmentSummary
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spaceName")]
    public string? SpaceName { get; init; }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectName")]
    public string? ProjectName { get; init; }

    /// <summary>
    /// The system-generated unique ID for the Dev Environment.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the Dev Environment was last updated, in coordinated universal time (UTC) timestamp format as specified in RFC 3339.
    /// </summary>
    [JsonPropertyName("lastUpdatedTime")]
    public required DateTimeOffset LastUpdatedTime { get; init; }

    /// <summary>
    /// The system-generated unique ID of the user who created the Dev Environment.
    /// </summary>
    [JsonPropertyName("creatorId")]
    public required string CreatorId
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

    /// <summary>
    /// The reason for the status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// Information about the repositories that will be cloned into the Dev Environment. If no rvalue is specified, no repository is cloned.
    /// </summary>
    [JsonPropertyName("repositories")]
    public required IReadOnlyList<DevEnvironmentRepositorySummary> Repositories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user-specified alias for the Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Information about the integrated development environment (IDE) configured for a Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ides")]
    public IReadOnlyList<Ide>? Ides { get; init; }

    /// <summary>
    /// The Amazon EC2 instace type used for the Dev Environment.
    /// </summary>
    [JsonPropertyName("instanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of time the Dev Environment will run without any activity detected before stopping, in minutes. Dev Environments consume compute minutes when running.
    /// </summary>
    [JsonPropertyName("inactivityTimeoutMinutes")]
    public required int InactivityTimeoutMinutes { get; init; }

    [JsonPropertyName("persistentStorage")]
    public required PersistentStorage PersistentStorage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the connection used to connect to Amazon VPC used when the Dev Environment was created, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConnectionName")]
    public string? VpcConnectionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DevEnvironmentSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SpaceName.ValueEquals(other.SpaceName)
            && ProjectName.ValueEquals(other.ProjectName)
            && Id.ValueEquals(other.Id)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && CreatorId.ValueEquals(other.CreatorId)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && Repositories.ValueEquals(other.Repositories)
            && Alias.ValueEquals(other.Alias)
            && Ides.ValueEquals(other.Ides)
            && InstanceType.ValueEquals(other.InstanceType)
            && InactivityTimeoutMinutes.ValueEquals(other.InactivityTimeoutMinutes)
            && PersistentStorage.ValueEquals(other.PersistentStorage)
            && VpcConnectionName.ValueEquals(other.VpcConnectionName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SpaceName);
        hash.AddValue(ProjectName);
        hash.AddValue(Id);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(CreatorId);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(Repositories);
        hash.AddValue(Alias);
        hash.AddValue(Ides);
        hash.AddValue(InstanceType);
        hash.AddValue(InactivityTimeoutMinutes);
        hash.AddValue(PersistentStorage);
        hash.AddValue(VpcConnectionName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
