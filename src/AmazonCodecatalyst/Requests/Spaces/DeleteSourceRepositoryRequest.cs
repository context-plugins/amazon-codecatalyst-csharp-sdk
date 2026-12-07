namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the DeleteSourceRepository operation.
/// </summary>
public sealed record DeleteSourceRepositoryRequest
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
    public required string Name { get; init; }
}
