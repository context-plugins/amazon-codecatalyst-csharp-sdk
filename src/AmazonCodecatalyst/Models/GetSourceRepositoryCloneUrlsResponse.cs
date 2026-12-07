using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record GetSourceRepositoryCloneUrlsResponse
{
    /// <summary>
    /// The HTTPS URL to use when cloning the source repository.
    /// </summary>
    [JsonPropertyName("https")]
    public required string Https
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
