using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Devenvironments;

/// <summary>
/// The inputs of the CreateDevEnvironment operation.
/// </summary>
public sealed record CreateDevEnvironmentRequest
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
