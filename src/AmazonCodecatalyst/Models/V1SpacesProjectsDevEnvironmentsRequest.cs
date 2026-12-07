using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record V1SpacesProjectsDevEnvironmentsRequest
{
    /// <summary>
    /// The source repository that contains the branch to clone into the Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("repositories")]
    public IReadOnlyList<RepositoryInput>? Repositories { get; init; }

    /// <summary>
    /// A user-specified idempotency token. Idempotency ensures that an API request completes only once. With an idempotent request, if the original request completes successfully, the subsequent retries return the result from the original successful request and have no additional effect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The user-defined alias for a Dev Environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alias")]
    public string? Alias { get; init; }

    /// <summary>
    /// Information about the integrated development environment (IDE) configured for a Dev Environment. An IDE is required to create a Dev Environment. For Dev Environment creation, this field contains configuration information and must be provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ides")]
    public IReadOnlyList<IdeConfiguration>? Ides { get; init; }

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
    /// The amount of time the Dev Environment will run without any activity detected before stopping, in minutes. Only whole integers are allowed. Dev Environments consume compute minutes when running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inactivityTimeoutMinutes")]
    public int? InactivityTimeoutMinutes { get; init; }

    [JsonPropertyName("persistentStorage")]
    public required PersistentStorageConfiguration PersistentStorage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the connection that will be used to connect to Amazon VPC, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vpcConnectionName")]
    public string? VpcConnectionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1SpacesProjectsDevEnvironmentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Repositories.ValueEquals(other.Repositories)
            && ClientToken.ValueEquals(other.ClientToken)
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
        hash.AddValue(Repositories);
        hash.AddValue(ClientToken);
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
