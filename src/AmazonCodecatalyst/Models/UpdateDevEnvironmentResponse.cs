using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record UpdateDevEnvironmentResponse
{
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
    public IReadOnlyList<IdeConfiguration>? Ides { get; init; }

    /// <summary>
    /// The Amazon EC2 instace type to use for the Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The amount of time the Dev Environment will run without any activity detected before stopping, in minutes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inactivityTimeoutMinutes")]
    public int? InactivityTimeoutMinutes { get; init; }

    /// <summary>
    /// A user-specified idempotency token. Idempotency ensures that an API request completes only once. With an idempotent request, if the original request completes successfully, the subsequent retries return the result from the original successful request and have no additional effect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDevEnvironmentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SpaceName.ValueEquals(other.SpaceName)
            && ProjectName.ValueEquals(other.ProjectName)
            && Alias.ValueEquals(other.Alias)
            && Ides.ValueEquals(other.Ides)
            && InstanceType.ValueEquals(other.InstanceType)
            && InactivityTimeoutMinutes.ValueEquals(other.InactivityTimeoutMinutes)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SpaceName);
        hash.AddValue(ProjectName);
        hash.AddValue(Alias);
        hash.AddValue(Ides);
        hash.AddValue(InstanceType);
        hash.AddValue(InactivityTimeoutMinutes);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
