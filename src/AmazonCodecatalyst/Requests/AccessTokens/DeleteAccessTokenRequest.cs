namespace AmazonCodecatalyst.Requests.AccessTokens;

/// <summary>
/// The inputs of the DeleteAccessToken operation.
/// </summary>
public sealed record DeleteAccessTokenRequest
{
    /// <summary>
    /// The ID of the personal access token to delete. You can find the IDs of all PATs associated with your Amazon Web Services Builder ID in a space by calling ListAccessTokens.
    /// </summary>
    public required string Id { get; init; }
}
