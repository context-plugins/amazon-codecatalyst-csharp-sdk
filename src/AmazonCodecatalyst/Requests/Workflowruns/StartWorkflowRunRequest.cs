using AmazonCodecatalyst.Models;

namespace AmazonCodecatalyst.Requests.Workflowruns;

/// <summary>
/// The inputs of the StartWorkflowRun operation.
/// </summary>
public sealed record StartWorkflowRunRequest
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
    /// The system-generated unique ID of the workflow. To retrieve a list of workflow IDs, use ListWorkflows.
    /// </summary>
    public required string WorkflowId { get; init; }

    public V1SpacesProjectsWorkflowRunsRequest? Body { get; init; }
}
