namespace AmazonCodecatalyst.Requests.Session;

/// <summary>
/// The inputs of the StopDevEnvironmentSession operation.
/// </summary>
public sealed record StopDevEnvironmentSessionRequest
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
    /// The system-generated unique ID of the Dev Environment. To obtain this ID, use ListDevEnvironments.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The system-generated unique ID of the Dev Environment session. This ID is returned by StartDevEnvironmentSession.
    /// </summary>
    public required string SessionId { get; init; }
}
