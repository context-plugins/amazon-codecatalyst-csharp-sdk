using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the CreateSourceRepository operation.
/// </summary>
public sealed record CreateSourceRepositoryRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    public required string ProjectName { get; init; }

    /// <summary>
    /// The name of the source repository. For more information about name requirements, see Quotas for source repositories.
    /// </summary>
    public required string Name { get; init; }

    public V1SpacesProjectsSourceRepositoriesNameRequest? Body { get; init; }
}
