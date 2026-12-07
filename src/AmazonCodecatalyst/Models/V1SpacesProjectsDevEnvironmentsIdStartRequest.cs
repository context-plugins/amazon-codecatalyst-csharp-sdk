using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record V1SpacesProjectsDevEnvironmentsIdStartRequest
{
    /// <summary>
    /// Information about the integrated development environment (IDE) configured for a Dev Environment.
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
    /// The amount of time the Dev Environment will run without any activity detected before stopping, in minutes. Only whole integers are allowed. Dev Environments consume compute minutes when running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inactivityTimeoutMinutes")]
    public int? InactivityTimeoutMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1SpacesProjectsDevEnvironmentsIdStartRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ides.ValueEquals(other.Ides)
            && InstanceType.ValueEquals(other.InstanceType)
            && InactivityTimeoutMinutes.ValueEquals(other.InactivityTimeoutMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ides);
        hash.AddValue(InstanceType);
        hash.AddValue(InactivityTimeoutMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
