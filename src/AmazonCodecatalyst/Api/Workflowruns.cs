using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonCodecatalyst.Core;
using AmazonCodecatalyst.Core.Exceptions;
using AmazonCodecatalyst.Core.Models;
using AmazonCodecatalyst.Core.Request;
using AmazonCodecatalyst.Core.Response;
using AmazonCodecatalyst.Errors;
using AmazonCodecatalyst.Models;
using AmazonCodecatalyst.Requests.Workflowruns;

namespace AmazonCodecatalyst.Api;

public sealed class Workflowruns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Workflowruns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Workflow Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkflowRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkflowRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a specified run of a workflow.
    /// </remarks>
    public Task<GetWorkflowRunResponse> GetWorkflowRun(GetWorkflowRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflowRuns/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("id", request.Id),
                new TemplateParam("projectName", request.ProjectName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowRunResponse>(),
            GetWorkflowRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workflow Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWorkflowRunResponse"/> of <see cref="GetWorkflowRunError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a specified run of a workflow.
    /// </remarks>
    public Task<ApiResult<GetWorkflowRunResponse, GetWorkflowRunError>> GetWorkflowRunAsResult(GetWorkflowRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflowRuns/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("id", request.Id),
                new TemplateParam("projectName", request.ProjectName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowRunResponse>(),
            GetWorkflowRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workflow Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkflowRunsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkflowRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of workflow runs of a specified workflow.
    /// </remarks>
    public Task<ListWorkflowRunsResponse> ListWorkflowRuns(ListWorkflowRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflowRuns"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [
                new Param("workflowId", request.WorkflowId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListWorkflowRunsResponse>(),
            ListWorkflowRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workflow Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWorkflowRunsResponse"/> of <see cref="ListWorkflowRunsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of workflow runs of a specified workflow.
    /// </remarks>
    public Task<ApiResult<ListWorkflowRunsResponse, ListWorkflowRunsError>> ListWorkflowRunsAsResult(ListWorkflowRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflowRuns"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [
                new Param("workflowId", request.WorkflowId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListWorkflowRunsResponse>(),
            ListWorkflowRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Workflow Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartWorkflowRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartWorkflowRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Begins a run of a specified workflow.
    /// </remarks>
    public Task<StartWorkflowRunResponse> StartWorkflowRun(StartWorkflowRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflowRuns"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [new Param("workflowId", request.WorkflowId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartWorkflowRunResponse>(),
            StartWorkflowRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Workflow Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartWorkflowRunResponse"/> of <see cref="StartWorkflowRunError"/> instance.</returns>
    /// <remarks>
    /// Begins a run of a specified workflow.
    /// </remarks>
    public Task<ApiResult<StartWorkflowRunResponse, StartWorkflowRunError>> StartWorkflowRunAsResult(StartWorkflowRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflowRuns"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [new Param("workflowId", request.WorkflowId)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartWorkflowRunResponse>(),
            StartWorkflowRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
