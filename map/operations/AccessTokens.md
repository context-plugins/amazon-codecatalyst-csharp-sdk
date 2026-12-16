<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessTokens — operations

Accessor: `client.AccessTokens` · Source: `src/AmazonCodecatalyst/Api/AccessTokens.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAccessToken

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccessToken(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAccessTokenResponse`
- **Result**: `Task<ApiResult<CreateAccessTokenResponse, CreateAccessTokenError>> CreateAccessTokenAsResult(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAccessTokenRequest` | `src/AmazonCodecatalyst/Requests/AccessTokens/CreateAccessTokenRequest.cs` |
| `V1AccessTokensRequest` | `src/AmazonCodecatalyst/Models/V1AccessTokensRequest.cs` |
| `CreateAccessTokenResponse` | `src/AmazonCodecatalyst/Models/CreateAccessTokenResponse.cs` |
| `CreateAccessTokenError` | `src/AmazonCodecatalyst/Errors/CreateAccessTokenError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### DeleteAccessToken

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccessToken(DeleteAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAccessTokenError>> DeleteAccessTokenAsResult(DeleteAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccessTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessTokenRequest` | `src/AmazonCodecatalyst/Requests/AccessTokens/DeleteAccessTokenRequest.cs` |
| `DeleteAccessTokenError` | `src/AmazonCodecatalyst/Errors/DeleteAccessTokenError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

### ListAccessTokens

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccessTokens(ListAccessTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAccessTokensResponse`
- **Result**: `Task<ApiResult<ListAccessTokensResponse, ListAccessTokensError>> ListAccessTokensAsResult(ListAccessTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAccessTokensError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAccessTokensRequest` | `src/AmazonCodecatalyst/Requests/AccessTokens/ListAccessTokensRequest.cs` |
| `V1AccessTokensRequestListAccessTokens` | `src/AmazonCodecatalyst/Models/V1AccessTokensRequestListAccessTokens.cs` |
| `ListAccessTokensResponse` | `src/AmazonCodecatalyst/Models/ListAccessTokensResponse.cs` |
| `ListAccessTokensError` | `src/AmazonCodecatalyst/Errors/ListAccessTokensError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

