using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListEventLogs operation.
/// </summary>
public sealed record ListEventLogsRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    public V1SpacesEventLogsRequest? Body { get; init; }
}
