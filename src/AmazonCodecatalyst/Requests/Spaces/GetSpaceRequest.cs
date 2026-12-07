namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the GetSpace operation.
/// </summary>
public sealed record GetSpaceRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string Name { get; init; }
}
