using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Operations;

/// <summary>
/// The inputs of the ListWorkflows operation.
/// </summary>
public sealed record ListWorkflowsRequest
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
    /// A token returned from a call to this API to indicate the next batch of results to return, if any.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to show in a single call to this API. If the number of results is larger than the number you specified, the response will include a NextToken element, which you can use to obtain additional results.
    /// </summary>
    public int? MaxResults { get; init; }

    public V1SpacesProjectsWorkflowsRequest? Body { get; init; }
}
