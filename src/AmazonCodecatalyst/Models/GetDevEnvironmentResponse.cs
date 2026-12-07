using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record GetDevEnvironmentResponse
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
    /// The current status of the Dev Environment.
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
    /// The source repository that contains the branch cloned into the Dev Environment.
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
    /// Information about the integrated development environment (IDE) configured for the Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ides")]
    public IReadOnlyList<Ide>? Ides { get; init; }

    /// <summary>
    /// The Amazon EC2 instace type to use for the Dev Environment.
    /// </summary>
    [JsonPropertyName("instanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The amount of time the Dev Environment will run without any activity detected before stopping, in minutes.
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

    public virtual bool Equals(GetDevEnvironmentResponse? other)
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
