namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the DeleteProject operation.
/// </summary>
public sealed record DeleteProjectRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The name of the project in the space. To retrieve a list of project names, use ListProjects.
    /// </summary>
    public required string Name { get; init; }
}
