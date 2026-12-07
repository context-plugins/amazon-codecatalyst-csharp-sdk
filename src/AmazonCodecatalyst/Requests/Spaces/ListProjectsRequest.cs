using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListProjects operation.
/// </summary>
public sealed record ListProjectsRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    public V1SpacesProjectsRequestListProjects? Body { get; init; }
}
