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
using AmazonCodecatalyst.Requests.Operations;

namespace AmazonCodecatalyst.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetWorkflowResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkflowError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a workflow.
    /// </remarks>
    public Task<GetWorkflowResponse> GetWorkflow(GetWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflows/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("id", request.Id),
                new TemplateParam("projectName", request.ProjectName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowResponse>(),
            GetWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Workflow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetWorkflowResponse"/> of <see cref="GetWorkflowError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a workflow.
    /// </remarks>
    public Task<ApiResult<GetWorkflowResponse, GetWorkflowError>> GetWorkflowAsResult(GetWorkflowRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflows/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("id", request.Id),
                new TemplateParam("projectName", request.ProjectName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetWorkflowResponse>(),
            GetWorkflowError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListWorkflowsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListWorkflowsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of workflows in a specified project.
    /// </remarks>
    public Task<ListWorkflowsResponse> ListWorkflows(ListWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflows"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListWorkflowsResponse>(),
            ListWorkflowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Workflows
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListWorkflowsResponse"/> of <see cref="ListWorkflowsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of workflows in a specified project.
    /// </remarks>
    public Task<ApiResult<ListWorkflowsResponse, ListWorkflowsError>> ListWorkflowsAsResult(ListWorkflowsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/workflows"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListWorkflowsResponse>(),
            ListWorkflowsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
