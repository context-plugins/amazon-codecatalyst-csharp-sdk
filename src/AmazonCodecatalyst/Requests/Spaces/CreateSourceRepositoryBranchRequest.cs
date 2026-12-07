using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the CreateSourceRepositoryBranch operation.
/// </summary>
public sealed record CreateSourceRepositoryBranchRequest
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
    /// The name of the repository where you want to create a branch.
    /// </summary>
    public required string SourceRepositoryName { get; init; }

    /// <summary>
    /// The name for the branch you're creating.
    /// </summary>
    public required string Name { get; init; }

    public V1SpacesProjectsSourceRepositoriesSourceRepositoryNameBranchesNameRequest? Body { get; init; }
}
