using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Devenvironments;

/// <summary>
/// The inputs of the UpdateDevEnvironment operation.
/// </summary>
public sealed record UpdateDevEnvironmentRequest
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

    public V1SpacesProjectsDevEnvironmentsIdRequest? Body { get; init; }
}
