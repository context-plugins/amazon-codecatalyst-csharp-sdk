using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Session;

/// <summary>
/// The inputs of the ListDevEnvironmentSessions operation.
/// </summary>
public sealed record ListDevEnvironmentSessionsRequest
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
    public required string DevEnvironmentId { get; init; }

    public V1SpacesProjectsDevEnvironmentsDevEnvironmentIdSessionsRequest? Body { get; init; }
}
