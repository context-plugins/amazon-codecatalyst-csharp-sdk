using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the StartDevEnvironmentSession2 operation.
/// </summary>
public sealed record StartDevEnvironmentSession2Request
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
    /// The system-generated unique ID of the Dev Environment.
    /// </summary>
    public required string Id { get; init; }

    public V1SpacesProjectsDevEnvironmentsIdSessionRequest? Body { get; init; }
}
