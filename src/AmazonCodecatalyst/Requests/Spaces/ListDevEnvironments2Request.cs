using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListDevEnvironments2 operation.
/// </summary>
public sealed record ListDevEnvironments2Request
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    public V1SpacesDevEnvironmentsRequest? Body { get; init; }
}
