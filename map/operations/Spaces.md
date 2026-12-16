<!-- Generated file — do not edit; regenerated with the SDK. -->

# Spaces — operations

Accessor: `client.Spaces` · Source: `src/AmazonCodecatalyst/Api/Spaces.cs` · 28 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDevEnvironment2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDevEnvironment2(CreateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`
- **Returns**: `CreateDevEnvironmentResponse`
- **Result**: `Task<ApiResult<CreateDevEnvironmentResponse, CreateDevEnvironment2Error>> CreateDevEnvironment2AsResult(CreateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDevEnvironment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDevEnvironment2Request` | `src/AmazonCodecatalyst/Requests/Spaces/CreateDevEnvironment2Request.cs` |
| `V1SpacesProjectsDevEnvironmentsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsRequest.cs` |
| `CreateDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/CreateDevEnvironmentResponse.cs` |
| `CreateDevEnvironment2Error` | `src/AmazonCodecatalyst/Errors/CreateDevEnvironment2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### CreateProject

- **Auth**: `options.Sigv4`
- **Signature**: `CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`
- **Returns**: `CreateProjectResponse`
- **Result**: `Task<ApiResult<CreateProjectResponse, CreateProjectError>> CreateProjectAsResult(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateProjectRequest` | `src/AmazonCodecatalyst/Requests/Spaces/CreateProjectRequest.cs` |
| `V1SpacesProjectsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsRequest.cs` |
| `CreateProjectResponse` | `src/AmazonCodecatalyst/Models/CreateProjectResponse.cs` |
| `CreateProjectError` | `src/AmazonCodecatalyst/Errors/CreateProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### CreateSourceRepository

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSourceRepository(CreateSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Name`
- **Returns**: `CreateSourceRepositoryResponse`
- **Result**: `Task<ApiResult<CreateSourceRepositoryResponse, CreateSourceRepositoryError>> CreateSourceRepositoryAsResult(CreateSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSourceRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSourceRepositoryRequest` | `src/AmazonCodecatalyst/Requests/Spaces/CreateSourceRepositoryRequest.cs` |
| `V1SpacesProjectsSourceRepositoriesNameRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsSourceRepositoriesNameRequest.cs` |
| `CreateSourceRepositoryResponse` | `src/AmazonCodecatalyst/Models/CreateSourceRepositoryResponse.cs` |
| `CreateSourceRepositoryError` | `src/AmazonCodecatalyst/Errors/CreateSourceRepositoryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### CreateSourceRepositoryBranch

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSourceRepositoryBranch(CreateSourceRepositoryBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `SourceRepositoryName`, `Name`
- **Returns**: `CreateSourceRepositoryBranchResponse`
- **Result**: `Task<ApiResult<CreateSourceRepositoryBranchResponse, CreateSourceRepositoryBranchError>> CreateSourceRepositoryBranchAsResult(CreateSourceRepositoryBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSourceRepositoryBranchError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSourceRepositoryBranchRequest` | `src/AmazonCodecatalyst/Requests/Spaces/CreateSourceRepositoryBranchRequest.cs` |
| `V1SpacesProjectsSourceRepositoriesSourceRepositoryNameBranchesNameRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsSourceRepositoriesSourceRepositoryNameBranchesNameRequest.cs` |
| `CreateSourceRepositoryBranchResponse` | `src/AmazonCodecatalyst/Models/CreateSourceRepositoryBranchResponse.cs` |
| `CreateSourceRepositoryBranchError` | `src/AmazonCodecatalyst/Errors/CreateSourceRepositoryBranchError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### DeleteDevEnvironment2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDevEnvironment2(DeleteDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `DeleteDevEnvironmentResponse`
- **Result**: `Task<ApiResult<DeleteDevEnvironmentResponse, DeleteDevEnvironment2Error>> DeleteDevEnvironment2AsResult(DeleteDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDevEnvironment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDevEnvironment2Request` | `src/AmazonCodecatalyst/Requests/Spaces/DeleteDevEnvironment2Request.cs` |
| `DeleteDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/DeleteDevEnvironmentResponse.cs` |
| `DeleteDevEnvironment2Error` | `src/AmazonCodecatalyst/Errors/DeleteDevEnvironment2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### DeleteProject

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `Name`
- **Returns**: `DeleteProjectResponse`
- **Result**: `Task<ApiResult<DeleteProjectResponse, DeleteProjectError>> DeleteProjectAsResult(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteProjectRequest` | `src/AmazonCodecatalyst/Requests/Spaces/DeleteProjectRequest.cs` |
| `DeleteProjectResponse` | `src/AmazonCodecatalyst/Models/DeleteProjectResponse.cs` |
| `DeleteProjectError` | `src/AmazonCodecatalyst/Errors/DeleteProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### DeleteSourceRepository

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSourceRepository(DeleteSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Name`
- **Returns**: `DeleteSourceRepositoryResponse`
- **Result**: `Task<ApiResult<DeleteSourceRepositoryResponse, DeleteSourceRepositoryError>> DeleteSourceRepositoryAsResult(DeleteSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSourceRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSourceRepositoryRequest` | `src/AmazonCodecatalyst/Requests/Spaces/DeleteSourceRepositoryRequest.cs` |
| `DeleteSourceRepositoryResponse` | `src/AmazonCodecatalyst/Models/DeleteSourceRepositoryResponse.cs` |
| `DeleteSourceRepositoryError` | `src/AmazonCodecatalyst/Errors/DeleteSourceRepositoryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### DeleteSpace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSpace(DeleteSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `DeleteSpaceResponse`
- **Result**: `Task<ApiResult<DeleteSpaceResponse, DeleteSpaceError>> DeleteSpaceAsResult(DeleteSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSpaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSpaceRequest` | `src/AmazonCodecatalyst/Requests/Spaces/DeleteSpaceRequest.cs` |
| `DeleteSpaceResponse` | `src/AmazonCodecatalyst/Models/DeleteSpaceResponse.cs` |
| `DeleteSpaceError` | `src/AmazonCodecatalyst/Errors/DeleteSpaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetDevEnvironment2

- **Auth**: `options.Sigv4`
- **Signature**: `GetDevEnvironment2(GetDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `GetDevEnvironmentResponse`
- **Result**: `Task<ApiResult<GetDevEnvironmentResponse, GetDevEnvironment2Error>> GetDevEnvironment2AsResult(GetDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDevEnvironment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDevEnvironment2Request` | `src/AmazonCodecatalyst/Requests/Spaces/GetDevEnvironment2Request.cs` |
| `GetDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/GetDevEnvironmentResponse.cs` |
| `GetDevEnvironment2Error` | `src/AmazonCodecatalyst/Errors/GetDevEnvironment2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetProject

- **Auth**: `options.Sigv4`
- **Signature**: `GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `Name`
- **Returns**: `GetProjectResponse`
- **Result**: `Task<ApiResult<GetProjectResponse, GetProjectError>> GetProjectAsResult(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProjectRequest` | `src/AmazonCodecatalyst/Requests/Spaces/GetProjectRequest.cs` |
| `GetProjectResponse` | `src/AmazonCodecatalyst/Models/GetProjectResponse.cs` |
| `GetProjectError` | `src/AmazonCodecatalyst/Errors/GetProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetSourceRepository

- **Auth**: `options.Sigv4`
- **Signature**: `GetSourceRepository(GetSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Name`
- **Returns**: `GetSourceRepositoryResponse`
- **Result**: `Task<ApiResult<GetSourceRepositoryResponse, GetSourceRepositoryError>> GetSourceRepositoryAsResult(GetSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSourceRepositoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSourceRepositoryRequest` | `src/AmazonCodecatalyst/Requests/Spaces/GetSourceRepositoryRequest.cs` |
| `GetSourceRepositoryResponse` | `src/AmazonCodecatalyst/Models/GetSourceRepositoryResponse.cs` |
| `GetSourceRepositoryError` | `src/AmazonCodecatalyst/Errors/GetSourceRepositoryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetSourceRepositoryCloneUrls

- **Auth**: `options.Sigv4`
- **Signature**: `GetSourceRepositoryCloneUrls(GetSourceRepositoryCloneUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `SourceRepositoryName`
- **Returns**: `GetSourceRepositoryCloneUrlsResponse`
- **Result**: `Task<ApiResult<GetSourceRepositoryCloneUrlsResponse, GetSourceRepositoryCloneUrlsError>> GetSourceRepositoryCloneUrlsAsResult(GetSourceRepositoryCloneUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSourceRepositoryCloneUrlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSourceRepositoryCloneUrlsRequest` | `src/AmazonCodecatalyst/Requests/Spaces/GetSourceRepositoryCloneUrlsRequest.cs` |
| `GetSourceRepositoryCloneUrlsResponse` | `src/AmazonCodecatalyst/Models/GetSourceRepositoryCloneUrlsResponse.cs` |
| `GetSourceRepositoryCloneUrlsError` | `src/AmazonCodecatalyst/Errors/GetSourceRepositoryCloneUrlsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetSpace

- **Auth**: `options.Sigv4`
- **Signature**: `GetSpace(GetSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetSpaceResponse`
- **Result**: `Task<ApiResult<GetSpaceResponse, GetSpaceError>> GetSpaceAsResult(GetSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSpaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSpaceRequest` | `src/AmazonCodecatalyst/Requests/Spaces/GetSpaceRequest.cs` |
| `GetSpaceResponse` | `src/AmazonCodecatalyst/Models/GetSpaceResponse.cs` |
| `GetSpaceError` | `src/AmazonCodecatalyst/Errors/GetSpaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetSubscription

- **Auth**: `options.Sigv4`
- **Signature**: `GetSubscription(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`
- **Returns**: `GetSubscriptionResponse`
- **Result**: `Task<ApiResult<GetSubscriptionResponse, GetSubscriptionError>> GetSubscriptionAsResult(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSubscriptionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSubscriptionRequest` | `src/AmazonCodecatalyst/Requests/Spaces/GetSubscriptionRequest.cs` |
| `GetSubscriptionResponse` | `src/AmazonCodecatalyst/Models/GetSubscriptionResponse.cs` |
| `GetSubscriptionError` | `src/AmazonCodecatalyst/Errors/GetSubscriptionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListDevEnvironmentSessions2

- **Auth**: `options.Sigv4`
- **Signature**: `ListDevEnvironmentSessions2(ListDevEnvironmentSessions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `DevEnvironmentId`
- **Returns**: `ListDevEnvironmentSessionsResponse`
- **Result**: `Task<ApiResult<ListDevEnvironmentSessionsResponse, ListDevEnvironmentSessions2Error>> ListDevEnvironmentSessions2AsResult(ListDevEnvironmentSessions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDevEnvironmentSessions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDevEnvironmentSessions2Request` | `src/AmazonCodecatalyst/Requests/Spaces/ListDevEnvironmentSessions2Request.cs` |
| `V1SpacesProjectsDevEnvironmentsDevEnvironmentIdSessionsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsDevEnvironmentIdSessionsRequest.cs` |
| `ListDevEnvironmentSessionsResponse` | `src/AmazonCodecatalyst/Models/ListDevEnvironmentSessionsResponse.cs` |
| `ListDevEnvironmentSessions2Error` | `src/AmazonCodecatalyst/Errors/ListDevEnvironmentSessions2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListDevEnvironments2

- **Auth**: `options.Sigv4`
- **Signature**: `ListDevEnvironments2(ListDevEnvironments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`
- **Returns**: `ListDevEnvironmentsResponse`
- **Result**: `Task<ApiResult<ListDevEnvironmentsResponse, ListDevEnvironments2Error>> ListDevEnvironments2AsResult(ListDevEnvironments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDevEnvironments2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDevEnvironments2Request` | `src/AmazonCodecatalyst/Requests/Spaces/ListDevEnvironments2Request.cs` |
| `V1SpacesDevEnvironmentsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesDevEnvironmentsRequest.cs` |
| `ListDevEnvironmentsResponse` | `src/AmazonCodecatalyst/Models/ListDevEnvironmentsResponse.cs` |
| `ListDevEnvironments2Error` | `src/AmazonCodecatalyst/Errors/ListDevEnvironments2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListEventLogs

- **Auth**: `options.Sigv4`
- **Signature**: `ListEventLogs(ListEventLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`
- **Returns**: `ListEventLogsResponse`
- **Result**: `Task<ApiResult<ListEventLogsResponse, ListEventLogsError>> ListEventLogsAsResult(ListEventLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventLogsRequest` | `src/AmazonCodecatalyst/Requests/Spaces/ListEventLogsRequest.cs` |
| `V1SpacesEventLogsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesEventLogsRequest.cs` |
| `ListEventLogsResponse` | `src/AmazonCodecatalyst/Models/ListEventLogsResponse.cs` |
| `ListEventLogsError` | `src/AmazonCodecatalyst/Errors/ListEventLogsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListProjects

- **Auth**: `options.Sigv4`
- **Signature**: `ListProjects(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`
- **Returns**: `ListProjectsResponse`
- **Result**: `Task<ApiResult<ListProjectsResponse, ListProjectsError>> ListProjectsAsResult(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProjectsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProjectsRequest` | `src/AmazonCodecatalyst/Requests/Spaces/ListProjectsRequest.cs` |
| `V1SpacesProjectsRequestListProjects` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsRequestListProjects.cs` |
| `ListProjectsResponse` | `src/AmazonCodecatalyst/Models/ListProjectsResponse.cs` |
| `ListProjectsError` | `src/AmazonCodecatalyst/Errors/ListProjectsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListSourceRepositories

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourceRepositories(ListSourceRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`
- **Returns**: `ListSourceRepositoriesResponse`
- **Result**: `Task<ApiResult<ListSourceRepositoriesResponse, ListSourceRepositoriesError>> ListSourceRepositoriesAsResult(ListSourceRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSourceRepositoriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourceRepositoriesRequest` | `src/AmazonCodecatalyst/Requests/Spaces/ListSourceRepositoriesRequest.cs` |
| `V1SpacesProjectsSourceRepositoriesRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsSourceRepositoriesRequest.cs` |
| `ListSourceRepositoriesResponse` | `src/AmazonCodecatalyst/Models/ListSourceRepositoriesResponse.cs` |
| `ListSourceRepositoriesError` | `src/AmazonCodecatalyst/Errors/ListSourceRepositoriesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListSourceRepositoryBranches

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourceRepositoryBranches(ListSourceRepositoryBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `SourceRepositoryName`
- **Returns**: `ListSourceRepositoryBranchesResponse`
- **Result**: `Task<ApiResult<ListSourceRepositoryBranchesResponse, ListSourceRepositoryBranchesError>> ListSourceRepositoryBranchesAsResult(ListSourceRepositoryBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSourceRepositoryBranchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourceRepositoryBranchesRequest` | `src/AmazonCodecatalyst/Requests/Spaces/ListSourceRepositoryBranchesRequest.cs` |
| `V1SpacesProjectsSourceRepositoriesSourceRepositoryNameBranchesRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsSourceRepositoriesSourceRepositoryNameBranchesRequest.cs` |
| `ListSourceRepositoryBranchesResponse` | `src/AmazonCodecatalyst/Models/ListSourceRepositoryBranchesResponse.cs` |
| `ListSourceRepositoryBranchesError` | `src/AmazonCodecatalyst/Errors/ListSourceRepositoryBranchesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListSpaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListSpaces(ListSpacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListSpacesResponse`
- **Result**: `Task<ApiResult<ListSpacesResponse, ListSpacesError>> ListSpacesAsResult(ListSpacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSpacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSpacesRequest` | `src/AmazonCodecatalyst/Requests/Spaces/ListSpacesRequest.cs` |
| `V1SpacesRequestListSpaces` | `src/AmazonCodecatalyst/Models/V1SpacesRequestListSpaces.cs` |
| `ListSpacesResponse` | `src/AmazonCodecatalyst/Models/ListSpacesResponse.cs` |
| `ListSpacesError` | `src/AmazonCodecatalyst/Errors/ListSpacesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StartDevEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `StartDevEnvironment(StartDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `StartDevEnvironmentResponse`
- **Result**: `Task<ApiResult<StartDevEnvironmentResponse, StartDevEnvironmentError>> StartDevEnvironmentAsResult(StartDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDevEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDevEnvironmentRequest` | `src/AmazonCodecatalyst/Requests/Spaces/StartDevEnvironmentRequest.cs` |
| `V1SpacesProjectsDevEnvironmentsIdStartRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsIdStartRequest.cs` |
| `StartDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/StartDevEnvironmentResponse.cs` |
| `StartDevEnvironmentError` | `src/AmazonCodecatalyst/Errors/StartDevEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StartDevEnvironmentSession2

- **Auth**: `options.Sigv4`
- **Signature**: `StartDevEnvironmentSession2(StartDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `StartDevEnvironmentSessionResponse`
- **Result**: `Task<ApiResult<StartDevEnvironmentSessionResponse, StartDevEnvironmentSession2Error>> StartDevEnvironmentSession2AsResult(StartDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDevEnvironmentSession2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDevEnvironmentSession2Request` | `src/AmazonCodecatalyst/Requests/Spaces/StartDevEnvironmentSession2Request.cs` |
| `V1SpacesProjectsDevEnvironmentsIdSessionRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsIdSessionRequest.cs` |
| `StartDevEnvironmentSessionResponse` | `src/AmazonCodecatalyst/Models/StartDevEnvironmentSessionResponse.cs` |
| `StartDevEnvironmentSession2Error` | `src/AmazonCodecatalyst/Errors/StartDevEnvironmentSession2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StopDevEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `StopDevEnvironment(StopDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `StopDevEnvironmentResponse`
- **Result**: `Task<ApiResult<StopDevEnvironmentResponse, StopDevEnvironmentError>> StopDevEnvironmentAsResult(StopDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDevEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDevEnvironmentRequest` | `src/AmazonCodecatalyst/Requests/Spaces/StopDevEnvironmentRequest.cs` |
| `StopDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/StopDevEnvironmentResponse.cs` |
| `StopDevEnvironmentError` | `src/AmazonCodecatalyst/Errors/StopDevEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StopDevEnvironmentSession2

- **Auth**: `options.Sigv4`
- **Signature**: `StopDevEnvironmentSession2(StopDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`, `SessionId`
- **Returns**: `StopDevEnvironmentSessionResponse`
- **Result**: `Task<ApiResult<StopDevEnvironmentSessionResponse, StopDevEnvironmentSession2Error>> StopDevEnvironmentSession2AsResult(StopDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDevEnvironmentSession2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDevEnvironmentSession2Request` | `src/AmazonCodecatalyst/Requests/Spaces/StopDevEnvironmentSession2Request.cs` |
| `StopDevEnvironmentSessionResponse` | `src/AmazonCodecatalyst/Models/StopDevEnvironmentSessionResponse.cs` |
| `StopDevEnvironmentSession2Error` | `src/AmazonCodecatalyst/Errors/StopDevEnvironmentSession2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### UpdateDevEnvironment2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDevEnvironment2(UpdateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `UpdateDevEnvironmentResponse`
- **Result**: `Task<ApiResult<UpdateDevEnvironmentResponse, UpdateDevEnvironment2Error>> UpdateDevEnvironment2AsResult(UpdateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDevEnvironment2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDevEnvironment2Request` | `src/AmazonCodecatalyst/Requests/Spaces/UpdateDevEnvironment2Request.cs` |
| `V1SpacesProjectsDevEnvironmentsIdRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsIdRequest.cs` |
| `UpdateDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/UpdateDevEnvironmentResponse.cs` |
| `UpdateDevEnvironment2Error` | `src/AmazonCodecatalyst/Errors/UpdateDevEnvironment2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### UpdateProject

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `Name`
- **Returns**: `UpdateProjectResponse`
- **Result**: `Task<ApiResult<UpdateProjectResponse, UpdateProjectError>> UpdateProjectAsResult(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProjectRequest` | `src/AmazonCodecatalyst/Requests/Spaces/UpdateProjectRequest.cs` |
| `V1SpacesProjectsRequestUpdateProject` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsRequestUpdateProject.cs` |
| `UpdateProjectResponse` | `src/AmazonCodecatalyst/Models/UpdateProjectResponse.cs` |
| `UpdateProjectError` | `src/AmazonCodecatalyst/Errors/UpdateProjectError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### UpdateSpace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSpace(UpdateSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `UpdateSpaceResponse`
- **Result**: `Task<ApiResult<UpdateSpaceResponse, UpdateSpaceError>> UpdateSpaceAsResult(UpdateSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSpaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSpaceRequest` | `src/AmazonCodecatalyst/Requests/Spaces/UpdateSpaceRequest.cs` |
| `V1SpacesRequest` | `src/AmazonCodecatalyst/Models/V1SpacesRequest.cs` |
| `UpdateSpaceResponse` | `src/AmazonCodecatalyst/Models/UpdateSpaceResponse.cs` |
| `UpdateSpaceError` | `src/AmazonCodecatalyst/Errors/UpdateSpaceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

