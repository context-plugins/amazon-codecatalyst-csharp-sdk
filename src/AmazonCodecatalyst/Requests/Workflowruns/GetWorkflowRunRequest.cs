namespace AmazonCodecatalyst.Requests.Workflowruns;

/// <summary>
/// The inputs of the GetWorkflowRun operation.
/// </summary>
public sealed record GetWorkflowRunRequest
{
    /// <summary>
    /// The name of the space.
    /// </summary>
    public required string SpaceName { get; init; }

    /// <summary>
    /// The ID of the workflow run. To retrieve a list of workflow run IDs, use ListWorkflowRuns.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The name of the project in the space.
    /// </summary>
    public required string ProjectName { get; init; }
}
