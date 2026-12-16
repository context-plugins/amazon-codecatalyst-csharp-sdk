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
using AmazonCodecatalyst.Requests.Spaces;

namespace AmazonCodecatalyst.Api;

public sealed class Spaces
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Spaces(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDevEnvironment2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a Dev Environment in Amazon CodeCatalyst, a cloud-based development environment that you can use to quickly work on the code stored in the source repositories of your project. When created in the Amazon CodeCatalyst console, by default a Dev Environment is configured to have a 2 core processor, 4GB of RAM, and 16GB of persistent storage. None of these defaults apply to a Dev Environment created programmatically.
    /// </remarks>
    public Task<CreateDevEnvironmentResponse> CreateDevEnvironment2(CreateDevEnvironment2Request request,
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
            CreateDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDevEnvironmentResponse"/> of <see cref="CreateDevEnvironment2Error"/> instance.</returns>
    /// <remarks>
    /// Creates a Dev Environment in Amazon CodeCatalyst, a cloud-based development environment that you can use to quickly work on the code stored in the source repositories of your project. When created in the Amazon CodeCatalyst console, by default a Dev Environment is configured to have a 2 core processor, 4GB of RAM, and 16GB of persistent storage. None of these defaults apply to a Dev Environment created programmatically.
    /// </remarks>
    public Task<ApiResult<CreateDevEnvironmentResponse, CreateDevEnvironment2Error>> CreateDevEnvironment2AsResult(CreateDevEnvironment2Request request,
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
            CreateDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a project in a specified space.
    /// </remarks>
    public Task<CreateProjectResponse> CreateProject(CreateProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProjectResponse>(),
            CreateProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateProjectResponse"/> of <see cref="CreateProjectError"/> instance.</returns>
    /// <remarks>
    /// Creates a project in a specified space.
    /// </remarks>
    public Task<ApiResult<CreateProjectResponse, CreateProjectError>> CreateProjectAsResult(CreateProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateProjectResponse>(),
            CreateProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Source Repository
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSourceRepositoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSourceRepositoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an empty Git-based source repository in a specified project. The repository is created with an initial empty commit with a default branch named main.
    /// </remarks>
    public Task<CreateSourceRepositoryResponse> CreateSourceRepository(CreateSourceRepositoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSourceRepositoryResponse>(),
            CreateSourceRepositoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Source Repository
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSourceRepositoryResponse"/> of <see cref="CreateSourceRepositoryError"/> instance.</returns>
    /// <remarks>
    /// Creates an empty Git-based source repository in a specified project. The repository is created with an initial empty commit with a default branch named main.
    /// </remarks>
    public Task<ApiResult<CreateSourceRepositoryResponse, CreateSourceRepositoryError>> CreateSourceRepositoryAsResult(CreateSourceRepositoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSourceRepositoryResponse>(),
            CreateSourceRepositoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Source Repository Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateSourceRepositoryBranchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSourceRepositoryBranchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a branch in a specified source repository in Amazon CodeCatalyst. This API only creates a branch in a source repository hosted in Amazon CodeCatalyst. You cannot use this API to create a branch in a linked repository.
    /// </remarks>
    public Task<CreateSourceRepositoryBranchResponse> CreateSourceRepositoryBranch(CreateSourceRepositoryBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{sourceRepositoryName}/branches/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("sourceRepositoryName", request.SourceRepositoryName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSourceRepositoryBranchResponse>(),
            CreateSourceRepositoryBranchError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Source Repository Branch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateSourceRepositoryBranchResponse"/> of <see cref="CreateSourceRepositoryBranchError"/> instance.</returns>
    /// <remarks>
    /// Creates a branch in a specified source repository in Amazon CodeCatalyst. This API only creates a branch in a source repository hosted in Amazon CodeCatalyst. You cannot use this API to create a branch in a linked repository.
    /// </remarks>
    public Task<ApiResult<CreateSourceRepositoryBranchResponse, CreateSourceRepositoryBranchError>> CreateSourceRepositoryBranchAsResult(CreateSourceRepositoryBranchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{sourceRepositoryName}/branches/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("sourceRepositoryName", request.SourceRepositoryName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateSourceRepositoryBranchResponse>(),
            CreateSourceRepositoryBranchError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDevEnvironment2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a Dev Environment.
    /// </remarks>
    public Task<DeleteDevEnvironmentResponse> DeleteDevEnvironment2(DeleteDevEnvironment2Request request,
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
            DeleteDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteDevEnvironmentResponse"/> of <see cref="DeleteDevEnvironment2Error"/> instance.</returns>
    /// <remarks>
    /// Deletes a Dev Environment.
    /// </remarks>
    public Task<ApiResult<DeleteDevEnvironmentResponse, DeleteDevEnvironment2Error>> DeleteDevEnvironment2AsResult(DeleteDevEnvironment2Request request,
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
            DeleteDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a project in a space.
    /// </remarks>
    public Task<DeleteProjectResponse> DeleteProject(DeleteProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{name}"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteProjectResponse>(),
            DeleteProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteProjectResponse"/> of <see cref="DeleteProjectError"/> instance.</returns>
    /// <remarks>
    /// Deletes a project in a space.
    /// </remarks>
    public Task<ApiResult<DeleteProjectResponse, DeleteProjectError>> DeleteProjectAsResult(DeleteProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{name}"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteProjectResponse>(),
            DeleteProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Source Repository
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteSourceRepositoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSourceRepositoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a source repository in Amazon CodeCatalyst. You cannot use this API to delete a linked repository. It can only be used to delete a Amazon CodeCatalyst source repository.
    /// </remarks>
    public Task<DeleteSourceRepositoryResponse> DeleteSourceRepository(DeleteSourceRepositoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSourceRepositoryResponse>(),
            DeleteSourceRepositoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Source Repository
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteSourceRepositoryResponse"/> of <see cref="DeleteSourceRepositoryError"/> instance.</returns>
    /// <remarks>
    /// Deletes a source repository in Amazon CodeCatalyst. You cannot use this API to delete a linked repository. It can only be used to delete a Amazon CodeCatalyst source repository.
    /// </remarks>
    public Task<ApiResult<DeleteSourceRepositoryResponse, DeleteSourceRepositoryError>> DeleteSourceRepositoryAsResult(DeleteSourceRepositoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSourceRepositoryResponse>(),
            DeleteSourceRepositoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Space
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteSpaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSpaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a space. Deleting a space cannot be undone. Additionally, since space names must be unique across Amazon CodeCatalyst, you cannot reuse names of deleted spaces.
    /// </remarks>
    public Task<DeleteSpaceResponse> DeleteSpace(DeleteSpaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSpaceResponse>(),
            DeleteSpaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Space
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteSpaceResponse"/> of <see cref="DeleteSpaceError"/> instance.</returns>
    /// <remarks>
    /// Deletes a space. Deleting a space cannot be undone. Additionally, since space names must be unique across Amazon CodeCatalyst, you cannot reuse names of deleted spaces.
    /// </remarks>
    public Task<ApiResult<DeleteSpaceResponse, DeleteSpaceError>> DeleteSpaceAsResult(DeleteSpaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteSpaceResponse>(),
            DeleteSpaceError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetDevEnvironment2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a Dev Environment for a source repository in a project. Dev Environments are specific to the user who creates them.
    /// </remarks>
    public Task<GetDevEnvironmentResponse> GetDevEnvironment2(GetDevEnvironment2Request request,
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
            GetDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDevEnvironmentResponse"/> of <see cref="GetDevEnvironment2Error"/> instance.</returns>
    /// <remarks>
    /// Returns information about a Dev Environment for a source repository in a project. Dev Environments are specific to the user who creates them.
    /// </remarks>
    public Task<ApiResult<GetDevEnvironmentResponse, GetDevEnvironment2Error>> GetDevEnvironment2AsResult(GetDevEnvironment2Request request,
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
            GetDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a project.
    /// </remarks>
    public Task<GetProjectResponse> GetProject(GetProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{name}"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProjectResponse>(),
            GetProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetProjectResponse"/> of <see cref="GetProjectError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a project.
    /// </remarks>
    public Task<ApiResult<GetProjectResponse, GetProjectError>> GetProjectAsResult(GetProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{name}"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetProjectResponse>(),
            GetProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Source Repository
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSourceRepositoryResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSourceRepositoryError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a source repository.
    /// </remarks>
    public Task<GetSourceRepositoryResponse> GetSourceRepository(GetSourceRepositoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSourceRepositoryResponse>(),
            GetSourceRepositoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Source Repository
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSourceRepositoryResponse"/> of <see cref="GetSourceRepositoryError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a source repository.
    /// </remarks>
    public Task<ApiResult<GetSourceRepositoryResponse, GetSourceRepositoryError>> GetSourceRepositoryAsResult(GetSourceRepositoryRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{name}"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("name", request.Name),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSourceRepositoryResponse>(),
            GetSourceRepositoryError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Source Repository Clone Urls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSourceRepositoryCloneUrlsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSourceRepositoryCloneUrlsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the URLs that can be used with a Git client to clone a source repository.
    /// </remarks>
    public Task<GetSourceRepositoryCloneUrlsResponse> GetSourceRepositoryCloneUrls(GetSourceRepositoryCloneUrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{sourceRepositoryName}/cloneUrls"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("sourceRepositoryName", request.SourceRepositoryName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSourceRepositoryCloneUrlsResponse>(),
            GetSourceRepositoryCloneUrlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Source Repository Clone Urls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSourceRepositoryCloneUrlsResponse"/> of <see cref="GetSourceRepositoryCloneUrlsError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the URLs that can be used with a Git client to clone a source repository.
    /// </remarks>
    public Task<ApiResult<GetSourceRepositoryCloneUrlsResponse, GetSourceRepositoryCloneUrlsError>> GetSourceRepositoryCloneUrlsAsResult(GetSourceRepositoryCloneUrlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{sourceRepositoryName}/cloneUrls"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("sourceRepositoryName", request.SourceRepositoryName),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSourceRepositoryCloneUrlsResponse>(),
            GetSourceRepositoryCloneUrlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Space
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSpaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSpaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about an space.
    /// </remarks>
    public Task<GetSpaceResponse> GetSpace(GetSpaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSpaceResponse>(),
            GetSpaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Space
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSpaceResponse"/> of <see cref="GetSpaceError"/> instance.</returns>
    /// <remarks>
    /// Returns information about an space.
    /// </remarks>
    public Task<ApiResult<GetSpaceResponse, GetSpaceError>> GetSpaceAsResult(GetSpaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSpaceResponse>(),
            GetSpaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSubscriptionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSubscriptionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about the Amazon Web Services account used for billing purposes and the billing plan for the space.
    /// </remarks>
    public Task<GetSubscriptionResponse> GetSubscription(GetSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/subscription"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionResponse>(),
            GetSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Subscription
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSubscriptionResponse"/> of <see cref="GetSubscriptionError"/> instance.</returns>
    /// <remarks>
    /// Returns information about the Amazon Web Services account used for billing purposes and the billing plan for the space.
    /// </remarks>
    public Task<ApiResult<GetSubscriptionResponse, GetSubscriptionError>> GetSubscriptionAsResult(GetSubscriptionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/subscription"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSubscriptionResponse>(),
            GetSubscriptionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dev Environment Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDevEnvironmentSessionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDevEnvironmentSessions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of active sessions for a Dev Environment in a project.
    /// </remarks>
    public Task<ListDevEnvironmentSessionsResponse> ListDevEnvironmentSessions2(ListDevEnvironmentSessions2Request request,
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
            ListDevEnvironmentSessions2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dev Environment Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDevEnvironmentSessionsResponse"/> of <see cref="ListDevEnvironmentSessions2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of active sessions for a Dev Environment in a project.
    /// </remarks>
    public Task<ApiResult<ListDevEnvironmentSessionsResponse, ListDevEnvironmentSessions2Error>> ListDevEnvironmentSessions2AsResult(ListDevEnvironmentSessions2Request request,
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
            ListDevEnvironmentSessions2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="ListDevEnvironments2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of Dev Environments in a project.
    /// </remarks>
    public Task<ListDevEnvironmentsResponse> ListDevEnvironments2(ListDevEnvironments2Request request,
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
            ListDevEnvironments2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Dev Environments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDevEnvironmentsResponse"/> of <see cref="ListDevEnvironments2Error"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of Dev Environments in a project.
    /// </remarks>
    public Task<ApiResult<ListDevEnvironmentsResponse, ListDevEnvironments2Error>> ListDevEnvironments2AsResult(ListDevEnvironments2Request request,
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
            ListDevEnvironments2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEventLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventLogsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of events that occurred during a specific time in a space. You can use these events to audit user and system activity in a space. For more information, see Monitoring in the Amazon CodeCatalyst User Guide. ListEventLogs guarantees events for the last 30 days in a given space. You can also view and retrieve a list of management events over the last 90 days for Amazon CodeCatalyst in the CloudTrail console by viewing Event history, or by creating a trail to create and maintain a record of events that extends past 90 days. For more information, see Working with CloudTrail Event History and Working with CloudTrail trails.
    /// </remarks>
    public Task<ListEventLogsResponse> ListEventLogs(ListEventLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/eventLogs"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListEventLogsResponse>(),
            ListEventLogsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEventLogsResponse"/> of <see cref="ListEventLogsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of events that occurred during a specific time in a space. You can use these events to audit user and system activity in a space. For more information, see Monitoring in the Amazon CodeCatalyst User Guide. ListEventLogs guarantees events for the last 30 days in a given space. You can also view and retrieve a list of management events over the last 90 days for Amazon CodeCatalyst in the CloudTrail console by viewing Event history, or by creating a trail to create and maintain a record of events that extends past 90 days. For more information, see Working with CloudTrail Event History and Working with CloudTrail trails.
    /// </remarks>
    public Task<ApiResult<ListEventLogsResponse, ListEventLogsError>> ListEventLogsAsResult(ListEventLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/eventLogs"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListEventLogsResponse>(),
            ListEventLogsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Projects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListProjectsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListProjectsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of projects.
    /// </remarks>
    public Task<ListProjectsResponse> ListProjects(ListProjectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListProjectsResponse>(),
            ListProjectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Projects
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListProjectsResponse"/> of <see cref="ListProjectsError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of projects.
    /// </remarks>
    public Task<ApiResult<ListProjectsResponse, ListProjectsError>> ListProjectsAsResult(ListProjectsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects"),
            [new TemplateParam("spaceName", request.SpaceName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListProjectsResponse>(),
            ListProjectsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Repositories
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSourceRepositoriesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSourceRepositoriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of source repositories in a project.
    /// </remarks>
    public Task<ListSourceRepositoriesResponse> ListSourceRepositories(ListSourceRepositoriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceRepositoriesResponse>(),
            ListSourceRepositoriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Repositories
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSourceRepositoriesResponse"/> of <see cref="ListSourceRepositoriesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of source repositories in a project.
    /// </remarks>
    public Task<ApiResult<ListSourceRepositoriesResponse, ListSourceRepositoriesError>> ListSourceRepositoriesAsResult(ListSourceRepositoriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("projectName", request.ProjectName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceRepositoriesResponse>(),
            ListSourceRepositoriesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Repository Branches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSourceRepositoryBranchesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSourceRepositoryBranchesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of branches in a specified source repository.
    /// </remarks>
    public Task<ListSourceRepositoryBranchesResponse> ListSourceRepositoryBranches(ListSourceRepositoryBranchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{sourceRepositoryName}/branches"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("sourceRepositoryName", request.SourceRepositoryName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceRepositoryBranchesResponse>(),
            ListSourceRepositoryBranchesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Source Repository Branches
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSourceRepositoryBranchesResponse"/> of <see cref="ListSourceRepositoryBranchesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of branches in a specified source repository.
    /// </remarks>
    public Task<ApiResult<ListSourceRepositoryBranchesResponse, ListSourceRepositoryBranchesError>> ListSourceRepositoryBranchesAsResult(ListSourceRepositoryBranchesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v1/spaces/{spaceName}/projects/{projectName}/sourceRepositories/{sourceRepositoryName}/branches"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("sourceRepositoryName", request.SourceRepositoryName),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSourceRepositoryBranchesResponse>(),
            ListSourceRepositoryBranchesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Spaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSpacesResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSpacesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves a list of spaces.
    /// </remarks>
    public Task<ListSpacesResponse> ListSpaces(ListSpacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSpacesResponse>(),
            ListSpacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Spaces
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSpacesResponse"/> of <see cref="ListSpacesError"/> instance.</returns>
    /// <remarks>
    /// Retrieves a list of spaces.
    /// </remarks>
    public Task<ApiResult<ListSpacesResponse, ListSpacesError>> ListSpacesAsResult(ListSpacesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ListSpacesResponse>(),
            ListSpacesError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartDevEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartDevEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a specified Dev Environment and puts it into an active state.
    /// </remarks>
    public Task<StartDevEnvironmentResponse> StartDevEnvironment(StartDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/start"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDevEnvironmentResponse>(),
            StartDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartDevEnvironmentResponse"/> of <see cref="StartDevEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Starts a specified Dev Environment and puts it into an active state.
    /// </remarks>
    public Task<ApiResult<StartDevEnvironmentResponse, StartDevEnvironmentError>> StartDevEnvironmentAsResult(StartDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/start"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartDevEnvironmentResponse>(),
            StartDevEnvironmentError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="StartDevEnvironmentSession2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a session for a specified Dev Environment.
    /// </remarks>
    public Task<StartDevEnvironmentSessionResponse> StartDevEnvironmentSession2(StartDevEnvironmentSession2Request request,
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
            StartDevEnvironmentSession2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Dev Environment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartDevEnvironmentSessionResponse"/> of <see cref="StartDevEnvironmentSession2Error"/> instance.</returns>
    /// <remarks>
    /// Starts a session for a specified Dev Environment.
    /// </remarks>
    public Task<ApiResult<StartDevEnvironmentSessionResponse, StartDevEnvironmentSession2Error>> StartDevEnvironmentSession2AsResult(StartDevEnvironmentSession2Request request,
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
            StartDevEnvironmentSession2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StopDevEnvironmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StopDevEnvironmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pauses a specified Dev Environment and places it in a non-running state. Stopped Dev Environments do not consume compute minutes.
    /// </remarks>
    public Task<StopDevEnvironmentResponse> StopDevEnvironment(StopDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/stop"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<StopDevEnvironmentResponse>(),
            StopDevEnvironmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopDevEnvironmentResponse"/> of <see cref="StopDevEnvironmentError"/> instance.</returns>
    /// <remarks>
    /// Pauses a specified Dev Environment and places it in a non-running state. Stopped Dev Environments do not consume compute minutes.
    /// </remarks>
    public Task<ApiResult<StopDevEnvironmentResponse, StopDevEnvironmentError>> StopDevEnvironmentAsResult(StopDevEnvironmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{projectName}/devEnvironments/{id}/stop"),
            [
                new TemplateParam("spaceName", request.SpaceName),
                new TemplateParam("projectName", request.ProjectName),
                new TemplateParam("id", request.Id),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<StopDevEnvironmentResponse>(),
            StopDevEnvironmentError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="StopDevEnvironmentSession2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stops a session for a specified Dev Environment.
    /// </remarks>
    public Task<StopDevEnvironmentSessionResponse> StopDevEnvironmentSession2(StopDevEnvironmentSession2Request request,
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
            StopDevEnvironmentSession2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stop Dev Environment Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StopDevEnvironmentSessionResponse"/> of <see cref="StopDevEnvironmentSession2Error"/> instance.</returns>
    /// <remarks>
    /// Stops a session for a specified Dev Environment.
    /// </remarks>
    public Task<ApiResult<StopDevEnvironmentSessionResponse, StopDevEnvironmentSession2Error>> StopDevEnvironmentSession2AsResult(StopDevEnvironmentSession2Request request,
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
            StopDevEnvironmentSession2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDevEnvironment2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes one or more values for a Dev Environment. Updating certain values of the Dev Environment will cause a restart.
    /// </remarks>
    public Task<UpdateDevEnvironmentResponse> UpdateDevEnvironment2(UpdateDevEnvironment2Request request,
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
            UpdateDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Dev Environment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDevEnvironmentResponse"/> of <see cref="UpdateDevEnvironment2Error"/> instance.</returns>
    /// <remarks>
    /// Changes one or more values for a Dev Environment. Updating certain values of the Dev Environment will cause a restart.
    /// </remarks>
    public Task<ApiResult<UpdateDevEnvironmentResponse, UpdateDevEnvironment2Error>> UpdateDevEnvironment2AsResult(UpdateDevEnvironment2Request request,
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
            UpdateDevEnvironment2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateProjectResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateProjectError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes one or more values for a project.
    /// </remarks>
    public Task<UpdateProjectResponse> UpdateProject(UpdateProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{spaceName}/projects/{name}"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateProjectResponse>(),
            UpdateProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Project
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateProjectResponse"/> of <see cref="UpdateProjectError"/> instance.</returns>
    /// <remarks>
    /// Changes one or more values for a project.
    /// </remarks>
    public Task<ApiResult<UpdateProjectResponse, UpdateProjectError>> UpdateProjectAsResult(UpdateProjectRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{spaceName}/projects/{name}"),
            [new TemplateParam("spaceName", request.SpaceName), new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateProjectResponse>(),
            UpdateProjectError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Space
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateSpaceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSpaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Changes one or more values for a space.
    /// </remarks>
    public Task<UpdateSpaceResponse> UpdateSpace(UpdateSpaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/spaces/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSpaceResponse>(),
            UpdateSpaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Space
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateSpaceResponse"/> of <see cref="UpdateSpaceError"/> instance.</returns>
    /// <remarks>
    /// Changes one or more values for a space.
    /// </remarks>
    public Task<ApiResult<UpdateSpaceResponse, UpdateSpaceError>> UpdateSpaceAsResult(UpdateSpaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/spaces/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateSpaceResponse>(),
            UpdateSpaceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
