namespace AmazonCodecatalyst.Requests.Operations;

/// <summary>
/// The inputs of the GetWorkflow operation.
/// </summary>
public sealed record GetWorkflowRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The ID of the workflow. To rerieve a list of workflow IDs, use ListWorkflows.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    public required string ProjectName { get; init; }
}
