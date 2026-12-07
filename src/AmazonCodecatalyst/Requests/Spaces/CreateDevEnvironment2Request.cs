using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the CreateDevEnvironment2 operation.
/// </summary>
public sealed record CreateDevEnvironment2Request
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    public required string ProjectName { get; init; }

    public V1SpacesProjectsDevEnvironmentsRequest? Body { get; init; }
}
