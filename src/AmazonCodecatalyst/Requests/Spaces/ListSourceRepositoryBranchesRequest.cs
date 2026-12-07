using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListSourceRepositoryBranches operation.
/// </summary>
public sealed record ListSourceRepositoryBranchesRequest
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
    /// The name of the source repository.
    /// </summary>
    public required string SourceRepositoryName { get; init; }

    public V1SpacesProjectsSourceRepositoriesSourceRepositoryNameBranchesRequest? Body { get; init; }
}
