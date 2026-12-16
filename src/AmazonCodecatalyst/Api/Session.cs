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
using AmazonCodecatalyst.Requests.Session;

namespace AmazonCodecatalyst.Api;

public sealed class Session
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Session(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// List Dev Environment Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDevEnvironmentSessionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDevEnvironmentSessionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of active sessions for a Dev Environment in a project.
    /// </remarks>
    public Task<ListDevEnvironmentSessionsResponse> ListDevEnvironmentSessions(ListDevEnvironmentSessionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{devEnvironmentId}/sessions"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("devEnvironmentId", request.DevEnvironmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDevEnvironmentSessionsResponse>(),
            ListDevEnvironmentSessionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dev Environment Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDevEnvironmentSessionsResponse"/> of <see cref="ListDevEnvironmentSessionsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of active sessions for a Dev Environment in a project.
    /// </remarks>
    public Task<ApiResult<ListDevEnvironmentSessionsResponse, ListDevEnvironmentSessionsError>> ListDevEnvironmentSessionsAsResult(ListDevEnvironmentSessionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{devEnvironmentId}/sessions"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("devEnvironmentId", request.DevEnvironmentId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDevEnvironmentSessionsResponse>(),
            ListDevEnvironmentSessionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Dev Environment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartDevEnvironmentSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDevEnvironmentSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a session for a specified Dev Environment.
    /// </remarks>
    public Task<StartDevEnvironmentSessionResponse> StartDevEnvironmentSession(StartDevEnvironmentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/session"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDevEnvironmentSessionResponse>(),
            StartDevEnvironmentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Dev Environment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartDevEnvironmentSessionResponse"/> of <see cref="StartDevEnvironmentSessionError"/> instance.</returns>
    /// <remarks>
    /// Starts a session for a specified Dev Environment.
    /// </remarks>
    public Task<ApiResult<StartDevEnvironmentSessionResponse, StartDevEnvironmentSessionError>> StartDevEnvironmentSessionAsResult(StartDevEnvironmentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/session"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDevEnvironmentSessionResponse>(),
            StartDevEnvironmentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Dev Environment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopDevEnvironmentSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopDevEnvironmentSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a session for a specified Dev Environment.
    /// </remarks>
    public Task<StopDevEnvironmentSessionResponse> StopDevEnvironmentSession(StopDevEnvironmentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/session/{sessionId}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<StopDevEnvironmentSessionResponse>(),
            StopDevEnvironmentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Dev Environment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopDevEnvironmentSessionResponse"/> of <see cref="StopDevEnvironmentSessionError"/> instance.</returns>
    /// <remarks>
    /// Stops a session for a specified Dev Environment.
    /// </remarks>
    public Task<ApiResult<StopDevEnvironmentSessionResponse, StopDevEnvironmentSessionError>> StopDevEnvironmentSessionAsResult(StopDevEnvironmentSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/session/{sessionId}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<StopDevEnvironmentSessionResponse>(),
            StopDevEnvironmentSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify Session
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="VerifySessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="VerifySessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verifies whether the calling user has a valid Amazon CodeCatalyst login and session. If successful, this returns the ID of the user in Amazon CodeCatalyst.
    /// </remarks>
    public Task<VerifySessionResponse> VerifySession(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/session"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VerifySessionResponse>(),
            VerifySessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify Session
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VerifySessionResponse"/> of <see cref="VerifySessionError"/> instance.</returns>
    /// <remarks>
    /// Verifies whether the calling user has a valid Amazon CodeCatalyst login and session. If successful, this returns the ID of the user in Amazon CodeCatalyst.
    /// </remarks>
    public Task<ApiResult<VerifySessionResponse, VerifySessionError>> VerifySessionAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/session"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<VerifySessionResponse>(),
            VerifySessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
