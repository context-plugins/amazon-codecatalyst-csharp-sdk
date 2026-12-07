using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record ProjectListFilter
{
    /// <summary>
    /// A key that can be used to sort results.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The values of the key.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<string> Values
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operator used to compare the fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comparisonOperator")]
    public string? ComparisonOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProjectListFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && Values.ValueEquals(other.Values)
            && ComparisonOperator.ValueEquals(other.ComparisonOperator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(Values);
        hash.AddValue(ComparisonOperator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
