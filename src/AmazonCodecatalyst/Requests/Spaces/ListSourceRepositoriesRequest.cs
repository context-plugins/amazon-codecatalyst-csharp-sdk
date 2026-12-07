using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListSourceRepositories operation.
/// </summary>
public sealed record ListSourceRepositoriesRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    public required string ProjectName { get; init; }

    public V1SpacesProjectsSourceRepositoriesRequest? Body { get; init; }
}
