using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Spaces;

/// <summary>
/// The inputs of the ListSpaces operation.
/// </summary>
public sealed record ListSpacesRequest
{
    public V1SpacesRequestListSpaces? Body { get; init; }
}
