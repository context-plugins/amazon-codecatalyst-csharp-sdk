<!-- Generated file — do not edit; regenerated with the SDK. -->

# Devenvironments — operations

Accessor: `client.Devenvironments` · Source: `src/AmazonCodecatalyst/Api/Devenvironments.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDevEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDevEnvironment(CreateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`
- **Returns**: `CreateDevEnvironmentResponse`
- **Result**: `Task<ApiResult<CreateDevEnvironmentResponse, CreateDevEnvironmentError>> CreateDevEnvironmentAsResult(CreateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDevEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDevEnvironmentRequest` | `src/AmazonCodecatalyst/Requests/Devenvironments/CreateDevEnvironmentRequest.cs` |
| `V1SpacesProjectsDevEnvironmentsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsRequest.cs` |
| `CreateDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/CreateDevEnvironmentResponse.cs` |
| `CreateDevEnvironmentError` | `src/AmazonCodecatalyst/Errors/CreateDevEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### DeleteDevEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDevEnvironment(DeleteDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `DeleteDevEnvironmentResponse`
- **Result**: `Task<ApiResult<DeleteDevEnvironmentResponse, DeleteDevEnvironmentError>> DeleteDevEnvironmentAsResult(DeleteDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDevEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDevEnvironmentRequest` | `src/AmazonCodecatalyst/Requests/Devenvironments/DeleteDevEnvironmentRequest.cs` |
| `DeleteDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/DeleteDevEnvironmentResponse.cs` |
| `DeleteDevEnvironmentError` | `src/AmazonCodecatalyst/Errors/DeleteDevEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### GetDevEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `GetDevEnvironment(GetDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `GetDevEnvironmentResponse`
- **Result**: `Task<ApiResult<GetDevEnvironmentResponse, GetDevEnvironmentError>> GetDevEnvironmentAsResult(GetDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDevEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDevEnvironmentRequest` | `src/AmazonCodecatalyst/Requests/Devenvironments/GetDevEnvironmentRequest.cs` |
| `GetDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/GetDevEnvironmentResponse.cs` |
| `GetDevEnvironmentError` | `src/AmazonCodecatalyst/Errors/GetDevEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListDevEnvironments

- **Auth**: `options.Sigv4`
- **Signature**: `ListDevEnvironments(ListDevEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`
- **Returns**: `ListDevEnvironmentsResponse`
- **Result**: `Task<ApiResult<ListDevEnvironmentsResponse, ListDevEnvironmentsError>> ListDevEnvironmentsAsResult(ListDevEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDevEnvironmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDevEnvironmentsRequest` | `src/AmazonCodecatalyst/Requests/Devenvironments/ListDevEnvironmentsRequest.cs` |
| `V1SpacesDevEnvironmentsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesDevEnvironmentsRequest.cs` |
| `ListDevEnvironmentsResponse` | `src/AmazonCodecatalyst/Models/ListDevEnvironmentsResponse.cs` |
| `ListDevEnvironmentsError` | `src/AmazonCodecatalyst/Errors/ListDevEnvironmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### UpdateDevEnvironment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDevEnvironment(UpdateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `UpdateDevEnvironmentResponse`
- **Result**: `Task<ApiResult<UpdateDevEnvironmentResponse, UpdateDevEnvironmentError>> UpdateDevEnvironmentAsResult(UpdateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDevEnvironmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDevEnvironmentRequest` | `src/AmazonCodecatalyst/Requests/Devenvironments/UpdateDevEnvironmentRequest.cs` |
| `V1SpacesProjectsDevEnvironmentsIdRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsIdRequest.cs` |
| `UpdateDevEnvironmentResponse` | `src/AmazonCodecatalyst/Models/UpdateDevEnvironmentResponse.cs` |
| `UpdateDevEnvironmentError` | `src/AmazonCodecatalyst/Errors/UpdateDevEnvironmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

