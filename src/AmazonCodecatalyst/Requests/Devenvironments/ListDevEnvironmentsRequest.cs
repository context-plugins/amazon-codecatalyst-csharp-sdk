using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Devenvironments;

/// <summary>
/// The inputs of the ListDevEnvironments operation.
/// </summary>
public sealed record ListDevEnvironmentsRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    public V1SpacesDevEnvironmentsRequest? Body { get; init; }
}
