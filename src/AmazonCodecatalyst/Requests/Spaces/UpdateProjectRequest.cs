using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the UpdateProject operation.
/// </summary>
public sealed record UpdateProjectRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The name of the project.
    /// </summary>
    public required string Name { get; init; }

    public V1SpacesProjectsRequestUpdateProject? Body { get; init; }
}
