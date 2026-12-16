<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCodecatalyst/Api/Operations.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetWorkflow

- **Auth**: `options.Sigv4`
- **Signature**: `GetWorkflow(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `Id`, `ProjectName`
- **Returns**: `GetWorkflowResponse`
- **Result**: `Task<ApiResult<GetWorkflowResponse, GetWorkflowError>> GetWorkflowAsResult(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkflowRequest` | `src/AmazonCodecatalyst/Requests/Operations/GetWorkflowRequest.cs` |
| `GetWorkflowResponse` | `src/AmazonCodecatalyst/Models/GetWorkflowResponse.cs` |
| `GetWorkflowError` | `src/AmazonCodecatalyst/Errors/GetWorkflowError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListWorkflows

- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkflows(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SpaceName`, `ProjectName`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListWorkflowsResponse`
- **Result**: `Task<ApiResult<ListWorkflowsResponse, ListWorkflowsError>> ListWorkflowsAsResult(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkflowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkflowsRequest` | `src/AmazonCodecatalyst/Requests/Operations/ListWorkflowsRequest.cs` |
| `V1SpacesProjectsWorkflowsRequest` | `src/AmazonCodecatalyst/Models/V1SpacesProjectsWorkflowsRequest.cs` |
| `ListWorkflowsResponse` | `src/AmazonCodecatalyst/Models/ListWorkflowsResponse.cs` |
| `ListWorkflowsError` | `src/AmazonCodecatalyst/Errors/ListWorkflowsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

