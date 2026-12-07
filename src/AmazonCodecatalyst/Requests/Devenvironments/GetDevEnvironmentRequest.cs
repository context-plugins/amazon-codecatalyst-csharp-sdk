namespace AmazonCodecatalyst.Requests.Devenvironments;

/// <summary>
/// The inputs of the GetDevEnvironment operation.
/// </summary>
public sealed record GetDevEnvironmentRequest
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
    /// The system-generated unique ID of the Dev Environment for which you want to view information. To retrieve a list of Dev Environment IDs, use ListDevEnvironments.
    /// </summary>
    public required string Id { get; init; }
}
