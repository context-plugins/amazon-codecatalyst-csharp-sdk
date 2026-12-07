using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Extensions;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record ExecuteCommandSessionConfiguration
{
    /// <summary>
    /// The command used at the beginning of the SSH session to a Dev Environment.
    /// </summary>
    [JsonPropertyName("command")]
    public required string Command
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of arguments containing arguments and members.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arguments")]
    public IReadOnlyList<string>? Arguments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExecuteCommandSessionConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Command.ValueEquals(other.Command)
            && Arguments.ValueEquals(other.Arguments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Command);
        hash.AddValue(Arguments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
