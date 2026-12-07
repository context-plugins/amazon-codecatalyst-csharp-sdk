namespace AmazonCodecatalyst.Requests.UserDetails;

/// <summary>
/// The inputs of the GetUserDetails operation.
/// </summary>
public sealed record GetUserDetailsRequest
{
    /// <summary>
    /// The system-generated unique ID of the user.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The name of the user as displayed in Amazon CodeCatalyst.
    /// </summary>
    public string? UserName { get; init; }
}
