using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the UpdateSpace operation.
/// </summary>
public sealed record UpdateSpaceRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string Name { get; init; }

    public V1SpacesRequest? Body { get; init; }
}
