<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserDetails — operations

Accessor: `client.UserDetails` · Source: `src/AmazonCodecatalyst/Api/UserDetails.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetUserDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetUserDetails(GetUserDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `id` ← `Id`, `userName` ← `UserName`
- **Returns**: `GetUserDetailsResponse`
- **Result**: `Task<ApiResult<GetUserDetailsResponse, GetUserDetailsError>> GetUserDetailsAsResult(GetUserDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetUserDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserDetailsRequest` | `src/AmazonCodecatalyst/Requests/UserDetails/GetUserDetailsRequest.cs` |
| `GetUserDetailsResponse` | `src/AmazonCodecatalyst/Models/GetUserDetailsResponse.cs` |
| `GetUserDetailsError` | `src/AmazonCodecatalyst/Errors/GetUserDetailsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCodecatalyst/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonCodecatalyst/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonCodecatalyst/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonCodecatalyst/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCodecatalyst/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonCodecatalyst/Models/ThrottlingException.cs` |

