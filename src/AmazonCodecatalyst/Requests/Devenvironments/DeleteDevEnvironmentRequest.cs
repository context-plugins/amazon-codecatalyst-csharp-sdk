namespace AmazonCodecatalyst.Requests.Devenvironments;

/// <summary>
/// The inputs of the DeleteDevEnvironment operation.
/// </summary>
public sealed record DeleteDevEnvironmentRequest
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
    /// The system-generated unique ID of the Dev Environment you want to delete. To retrieve a list of Dev Environment IDs, use ListDevEnvironments.
    /// </summary>
    public required string Id { get; init; }
}
