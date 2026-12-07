using System;
using System.Text.Json.Serialization;
using AmazonCodecatalyst.Core.Models;

namespace AmazonCodecatalyst.Models;

public record V1SpacesProjectsDevEnvironmentsIdSessionRequest
{
    [JsonPropertyName("sessionConfiguration")]
    public required DevEnvironmentSessionConfiguration SessionConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
