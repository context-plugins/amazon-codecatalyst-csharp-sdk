<!-- Generated file — do not edit; regenerated with the SDK. -->

# Session — operations

Accessor: `client.Session` · Source: `src/AmazonCodecatalyst/Api/Session.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListDevEnvironmentSessions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDevEnvironmentSessions(ListDevEnvironmentSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `DevEnvironmentId`
- **Returns**: `ListDevEnvironmentSessionsResponse`
- **Result**: `Task<ApiResult<ListDevEnvironmentSessionsResponse, ListDevEnvironmentSessionsError>> ListDevEnvironmentSessionsAsResult(ListDevEnvironmentSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDevEnvironmentSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDevEnvironmentSessionsRequest` | `src/AmazonCodecatalyst/Requests/Session/ListDevEnvironmentSessionsRequest.cs` |
| `V1SpacesProjectsDevEnvironmentsDevEnvironmentIdSessionsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsDevEnvironmentIdSessionsRequest.cs` |
| `ListDevEnvironmentSessionsResponse` | `src/AmazonCodecatalyst/Models/ListDevEnvironmentSessionsResponse.cs` |
| `ListDevEnvironmentSessionsError` | `src/AmazonCodecatalyst/Errors/ListDevEnvironmentSessionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StartDevEnvironmentSession

- **Auth**: `options.Sigv4`
- **Signature**: `StartDevEnvironmentSession(StartDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`
- **Returns**: `StartDevEnvironmentSessionResponse`
- **Result**: `Task<ApiResult<StartDevEnvironmentSessionResponse, StartDevEnvironmentSessionError>> StartDevEnvironmentSessionAsResult(StartDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDevEnvironmentSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDevEnvironmentSessionRequest` | `src/AmazonCodecatalyst/Requests/Session/StartDevEnvironmentSessionRequest.cs` |
| `V1SpacesProjectsDevEnvironmentsIdSessionRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsDevEnvironmentsIdSessionRequest.cs` |
| `StartDevEnvironmentSessionResponse` | `src/AmazonCodecatalyst/Models/StartDevEnvironmentSessionResponse.cs` |
| `StartDevEnvironmentSessionError` | `src/AmazonCodecatalyst/Errors/StartDevEnvironmentSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StopDevEnvironmentSession

- **Auth**: `options.Sigv4`
- **Signature**: `StopDevEnvironmentSession(StopDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `Id`, `SessionId`
- **Returns**: `StopDevEnvironmentSessionResponse`
- **Result**: `Task<ApiResult<StopDevEnvironmentSessionResponse, StopDevEnvironmentSessionError>> StopDevEnvironmentSessionAsResult(StopDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopDevEnvironmentSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopDevEnvironmentSessionRequest` | `src/AmazonCodecatalyst/Requests/Session/StopDevEnvironmentSessionRequest.cs` |
| `StopDevEnvironmentSessionResponse` | `src/AmazonCodecatalyst/Models/StopDevEnvironmentSessionResponse.cs` |
| `StopDevEnvironmentSessionError` | `src/AmazonCodecatalyst/Errors/StopDevEnvironmentSessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### VerifySession

- **Auth**: `options.Sigv4`
- **Signature**: `VerifySession(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `VerifySessionResponse`
- **Result**: `Task<ApiResult<VerifySessionResponse, VerifySessionError>> VerifySessionAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<VerifySessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifySessionResponse` | `src/AmazonCodecatalyst/Models/VerifySessionResponse.cs` |
| `VerifySessionError` | `src/AmazonCodecatalyst/Errors/VerifySessionError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

