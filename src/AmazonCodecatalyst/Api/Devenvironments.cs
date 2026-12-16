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
using AmazonCodecatalyst.Requests.Devenvironments;

namespace AmazonCodecatalyst.Api;

public sealed class Devenvironments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Devenvironments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDevEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDevEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a Dev Environment in Amazon CodeCatalyst, a cloud-based development environment that you can use to quickly work on the code stored in the source repositories of your project. When created in the Amazon CodeCatalyst console, by default a Dev Environment is configured to have a 2 core processor, 4GB of RAM, and 16GB of persistent storage. None of these defaults apply to a Dev Environment created programmatically.
    /// </remarks>
    public Task<CreateDevEnvironmentResponse> CreateDevEnvironment(CreateDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDevEnvironmentResponse>(),
            CreateDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDevEnvironmentResponse"/> of <see cref="CreateDevEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Creates a Dev Environment in Amazon CodeCatalyst, a cloud-based development environment that you can use to quickly work on the code stored in the source repositories of your project. When created in the Amazon CodeCatalyst console, by default a Dev Environment is configured to have a 2 core processor, 4GB of RAM, and 16GB of persistent storage. None of these defaults apply to a Dev Environment created programmatically.
    /// </remarks>
    public Task<ApiResult<CreateDevEnvironmentResponse, CreateDevEnvironmentError>> CreateDevEnvironmentAsResult(CreateDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDevEnvironmentResponse>(),
            CreateDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteDevEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDevEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a Dev Environment.
    /// </remarks>
    public Task<DeleteDevEnvironmentResponse> DeleteDevEnvironment(DeleteDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDevEnvironmentResponse>(),
            DeleteDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDevEnvironmentResponse"/> of <see cref="DeleteDevEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Deletes a Dev Environment.
    /// </remarks>
    public Task<ApiResult<DeleteDevEnvironmentResponse, DeleteDevEnvironmentError>> DeleteDevEnvironmentAsResult(DeleteDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteDevEnvironmentResponse>(),
            DeleteDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDevEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDevEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a Dev Environment for a source repository in a project. Dev Environments are specific to the user who creates them.
    /// </remarks>
    public Task<GetDevEnvironmentResponse> GetDevEnvironment(GetDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDevEnvironmentResponse>(),
            GetDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDevEnvironmentResponse"/> of <see cref="GetDevEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a Dev Environment for a source repository in a project. Dev Environments are specific to the user who creates them.
    /// </remarks>
    public Task<ApiResult<GetDevEnvironmentResponse, GetDevEnvironmentError>> GetDevEnvironmentAsResult(GetDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDevEnvironmentResponse>(),
            GetDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dev Environments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDevEnvironmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDevEnvironmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of Dev Environments in a project.
    /// </remarks>
    public Task<ListDevEnvironmentsResponse> ListDevEnvironments(ListDevEnvironmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/devEnvironments"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDevEnvironmentsResponse>(),
            ListDevEnvironmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dev Environments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDevEnvironmentsResponse"/> of <see cref="ListDevEnvironmentsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of Dev Environments in a project.
    /// </remarks>
    public Task<ApiResult<ListDevEnvironmentsResponse, ListDevEnvironmentsError>> ListDevEnvironmentsAsResult(ListDevEnvironmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/devEnvironments"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListDevEnvironmentsResponse>(),
            ListDevEnvironmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDevEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDevEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes one or more values for a Dev Environment. Updating certain values of the Dev Environment will cause a restart.
    /// </remarks>
    public Task<UpdateDevEnvironmentResponse> UpdateDevEnvironment(UpdateDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDevEnvironmentResponse>(),
            UpdateDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDevEnvironmentResponse"/> of <see cref="UpdateDevEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Changes one or more values for a Dev Environment. Updating certain values of the Dev Environment will cause a restart.
    /// </remarks>
    public Task<ApiResult<UpdateDevEnvironmentResponse, UpdateDevEnvironmentError>> UpdateDevEnvironmentAsResult(UpdateDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDevEnvironmentResponse>(),
            UpdateDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
