namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the GetSubscription operation.
/// </summary>
public sealed record GetSubscriptionRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }
}
