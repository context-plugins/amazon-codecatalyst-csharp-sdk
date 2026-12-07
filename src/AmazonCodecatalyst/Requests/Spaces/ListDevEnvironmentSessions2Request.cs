using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListDevEnvironmentSessions2 operation.
/// </summary>
public sealed record ListDevEnvironmentSessions2Request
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
