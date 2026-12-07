namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the DeleteSpace operation.
/// </summary>
public sealed record DeleteSpaceRequest
{
    /// <summary>
    /// The name of the space. To retrieve a list of space names, use ListSpaces.
    /// </summary>
    public required string Name { get; init; }
}
