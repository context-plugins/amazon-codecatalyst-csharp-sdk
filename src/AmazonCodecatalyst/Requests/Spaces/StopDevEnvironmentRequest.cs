namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the StopDevEnvironment operation.
/// </summary>
public sealed record StopDevEnvironmentRequest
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
}
