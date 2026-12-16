<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workflowruns — operations

Accessor: `client.Workflowruns` · Source: `src/AmazonCodecatalyst/Api/Workflowruns.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetWorkflowRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkflowRun(GetWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `Id`, `ProjectName`
- **Returns**: `GetWorkflowRunResponse`
- **Result**: `Task<ApiResult<GetWorkflowRunResponse, GetWorkflowRunError>> GetWorkflowRunAsResult(GetWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkflowRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkflowRunRequest` | `src/AmazonCodecatalyst/Requests/Workflowruns/GetWorkflowRunRequest.cs` |
| `GetWorkflowRunResponse` | `src/AmazonCodecatalyst/Models/GetWorkflowRunResponse.cs` |
| `GetWorkflowRunError` | `src/AmazonCodecatalyst/Errors/GetWorkflowRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListWorkflowRuns

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkflowRuns(ListWorkflowRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`
- **Query params (wire ← C#)**: `workflowId` ← `WorkflowId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListWorkflowRunsResponse`
- **Result**: `Task<ApiResult<ListWorkflowRunsResponse, ListWorkflowRunsError>> ListWorkflowRunsAsResult(ListWorkflowRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkflowRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkflowRunsRequest` | `src/AmazonCodecatalyst/Requests/Workflowruns/ListWorkflowRunsRequest.cs` |
| `V1SpacesProjectsWorkflowRunsRequestListWorkflowRuns` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsWorkflowRunsRequestListWorkflowRuns.cs` |
| `ListWorkflowRunsResponse` | `src/AmazonCodecatalyst/Models/ListWorkflowRunsResponse.cs` |
| `ListWorkflowRunsError` | `src/AmazonCodecatalyst/Errors/ListWorkflowRunsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### StartWorkflowRun

- **Auth**: `options.Sigv4`
- **Signature**: `StartWorkflowRun(StartWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`, `WorkflowId`
- **Query params (wire ← C#)**: `workflowId` ← `WorkflowId`
- **Returns**: `StartWorkflowRunResponse`
- **Result**: `Task<ApiResult<StartWorkflowRunResponse, StartWorkflowRunError>> StartWorkflowRunAsResult(StartWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartWorkflowRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartWorkflowRunRequest` | `src/AmazonCodecatalyst/Requests/Workflowruns/StartWorkflowRunRequest.cs` |
| `V1SpacesProjectsWorkflowRunsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsWorkflowRunsRequest.cs` |
| `StartWorkflowRunResponse` | `src/AmazonCodecatalyst/Models/StartWorkflowRunResponse.cs` |
| `StartWorkflowRunError` | `src/AmazonCodecatalyst/Errors/StartWorkflowRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

