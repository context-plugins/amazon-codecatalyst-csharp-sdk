# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCodecatalystClient](src/AmazonCodecatalyst/AmazonCodecatalystClient.cs)

## AccessTokens

> Source: [AccessTokens](src/AmazonCodecatalyst/Api/AccessTokens.cs)

<details>
<summary><code>Task&lt;CreateAccessTokenResponse&gt; CreateAccessToken(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a personal access token (PAT) for the current user. A personal access token (PAT) is similar to a password. It is associated with your user identity for use across all spaces and projects in Amazon CodeCatalyst. You use PATs to access CodeCatalyst from resources that include integrated development environments (IDEs) and Git-based source repositories. PATs represent you in Amazon CodeCatalyst and you can manage them in your user settings.For more information, see Managing personal access tokens in Amazon CodeCatalyst.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessTokens.CreateAccessToken(new CreateAccessTokenRequest());
    // TODO: Handle 'response' of type CreateAccessTokenResponse
}
catch (ApiException<CreateAccessTokenError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessTokens.CreateAccessTokenAsResult(new CreateAccessTokenRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAccessTokenResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAccessTokenRequest](src/AmazonCodecatalyst/Requests/AccessTokens/CreateAccessTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAccessTokenResponse](src/AmazonCodecatalyst/Models/CreateAccessTokenResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[CreateAccessTokenError](src/AmazonCodecatalyst/Errors/CreateAccessTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAccessTokenResponse, CreateAccessTokenError&gt;&gt; CreateAccessTokenAsResult(CreateAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccessToken(DeleteAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified personal access token (PAT). A personal access token can only be deleted by the user who created it.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessTokens.DeleteAccessToken(new DeleteAccessTokenRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAccessTokenError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessTokens.DeleteAccessTokenAsResult(new DeleteAccessTokenRequest
{
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccessTokenRequest](src/AmazonCodecatalyst/Requests/AccessTokens/DeleteAccessTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[DeleteAccessTokenError](src/AmazonCodecatalyst/Errors/DeleteAccessTokenError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAccessTokenError&gt;&gt; DeleteAccessTokenAsResult(DeleteAccessTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAccessTokensResponse&gt; ListAccessTokens(ListAccessTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all personal access tokens (PATs) associated with the user who calls the API. You can only list PATs associated with your Amazon Web Services Builder ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.AccessTokens.ListAccessTokens(new ListAccessTokensRequest());
    // TODO: Handle 'response' of type ListAccessTokensResponse
}
catch (ApiException<ListAccessTokensError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AccessTokens.ListAccessTokensAsResult(new ListAccessTokensRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAccessTokensResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAccessTokensRequest](src/AmazonCodecatalyst/Requests/AccessTokens/ListAccessTokensRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAccessTokensResponse](src/AmazonCodecatalyst/Models/ListAccessTokensResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListAccessTokensError](src/AmazonCodecatalyst/Errors/ListAccessTokensError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAccessTokensResponse, ListAccessTokensError&gt;&gt; ListAccessTokensAsResult(ListAccessTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Devenvironments

> Source: [Devenvironments](src/AmazonCodecatalyst/Api/Devenvironments.cs)

<details>
<summary><code>Task&lt;CreateDevEnvironmentResponse&gt; CreateDevEnvironment(CreateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Dev Environment in Amazon CodeCatalyst, a cloud-based development environment that you can use to quickly work on the code stored in the source repositories of your project. When created in the Amazon CodeCatalyst console, by default a Dev Environment is configured to have a 2 core processor, 4GB of RAM, and 16GB of persistent storage. None of these defaults apply to a Dev Environment created programmatically.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devenvironments.CreateDevEnvironment(new CreateDevEnvironmentRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type CreateDevEnvironmentResponse
}
catch (ApiException<CreateDevEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devenvironments.CreateDevEnvironmentAsResult(new CreateDevEnvironmentRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDevEnvironmentRequest](src/AmazonCodecatalyst/Requests/Devenvironments/CreateDevEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDevEnvironmentResponse](src/AmazonCodecatalyst/Models/CreateDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[CreateDevEnvironmentError](src/AmazonCodecatalyst/Errors/CreateDevEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDevEnvironmentResponse, CreateDevEnvironmentError&gt;&gt; CreateDevEnvironmentAsResult(CreateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDevEnvironmentResponse&gt; DeleteDevEnvironment(DeleteDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Dev Environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devenvironments.DeleteDevEnvironment(new DeleteDevEnvironmentRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDevEnvironmentResponse
}
catch (ApiException<DeleteDevEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devenvironments.DeleteDevEnvironmentAsResult(new DeleteDevEnvironmentRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDevEnvironmentRequest](src/AmazonCodecatalyst/Requests/Devenvironments/DeleteDevEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDevEnvironmentResponse](src/AmazonCodecatalyst/Models/DeleteDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[DeleteDevEnvironmentError](src/AmazonCodecatalyst/Errors/DeleteDevEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDevEnvironmentResponse, DeleteDevEnvironmentError&gt;&gt; DeleteDevEnvironmentAsResult(DeleteDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDevEnvironmentResponse&gt; GetDevEnvironment(GetDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a Dev Environment for a source repository in a project. Dev Environments are specific to the user who creates them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devenvironments.GetDevEnvironment(new GetDevEnvironmentRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetDevEnvironmentResponse
}
catch (ApiException<GetDevEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devenvironments.GetDevEnvironmentAsResult(new GetDevEnvironmentRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDevEnvironmentRequest](src/AmazonCodecatalyst/Requests/Devenvironments/GetDevEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDevEnvironmentResponse](src/AmazonCodecatalyst/Models/GetDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetDevEnvironmentError](src/AmazonCodecatalyst/Errors/GetDevEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDevEnvironmentResponse, GetDevEnvironmentError&gt;&gt; GetDevEnvironmentAsResult(GetDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDevEnvironmentsResponse&gt; ListDevEnvironments(ListDevEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of Dev Environments in a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devenvironments.ListDevEnvironments(new ListDevEnvironmentsRequest
    {
        SpaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListDevEnvironmentsResponse
}
catch (ApiException<ListDevEnvironmentsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devenvironments.ListDevEnvironmentsAsResult(new ListDevEnvironmentsRequest
{
    SpaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDevEnvironmentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDevEnvironmentsRequest](src/AmazonCodecatalyst/Requests/Devenvironments/ListDevEnvironmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDevEnvironmentsResponse](src/AmazonCodecatalyst/Models/ListDevEnvironmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListDevEnvironmentsError](src/AmazonCodecatalyst/Errors/ListDevEnvironmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDevEnvironmentsResponse, ListDevEnvironmentsError&gt;&gt; ListDevEnvironmentsAsResult(ListDevEnvironmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDevEnvironmentResponse&gt; UpdateDevEnvironment(UpdateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes one or more values for a Dev Environment. Updating certain values of the Dev Environment will cause a restart.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Devenvironments.UpdateDevEnvironment(new UpdateDevEnvironmentRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDevEnvironmentResponse
}
catch (ApiException<UpdateDevEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Devenvironments.UpdateDevEnvironmentAsResult(new UpdateDevEnvironmentRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDevEnvironmentRequest](src/AmazonCodecatalyst/Requests/Devenvironments/UpdateDevEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDevEnvironmentResponse](src/AmazonCodecatalyst/Models/UpdateDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[UpdateDevEnvironmentError](src/AmazonCodecatalyst/Errors/UpdateDevEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDevEnvironmentResponse, UpdateDevEnvironmentError&gt;&gt; UpdateDevEnvironmentAsResult(UpdateDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCodecatalyst/Api/Operations.cs)

<details>
<summary><code>Task&lt;GetWorkflowResponse&gt; GetWorkflow(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetWorkflow(new GetWorkflowRequest
    {
        SpaceName = "some example string",
        Id = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type GetWorkflowResponse
}
catch (ApiException<GetWorkflowError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetWorkflowAsResult(new GetWorkflowRequest
{
    SpaceName = "some example string",
    Id = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkflowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkflowRequest](src/AmazonCodecatalyst/Requests/Operations/GetWorkflowRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkflowResponse](src/AmazonCodecatalyst/Models/GetWorkflowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetWorkflowError](src/AmazonCodecatalyst/Errors/GetWorkflowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkflowResponse, GetWorkflowError&gt;&gt; GetWorkflowAsResult(GetWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkflowsResponse&gt; ListWorkflows(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of workflows in a specified project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListWorkflows(new ListWorkflowsRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type ListWorkflowsResponse
}
catch (ApiException<ListWorkflowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListWorkflowsAsResult(new ListWorkflowsRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWorkflowsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkflowsRequest](src/AmazonCodecatalyst/Requests/Operations/ListWorkflowsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkflowsResponse](src/AmazonCodecatalyst/Models/ListWorkflowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListWorkflowsError](src/AmazonCodecatalyst/Errors/ListWorkflowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWorkflowsResponse, ListWorkflowsError&gt;&gt; ListWorkflowsAsResult(ListWorkflowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Session

> Source: [Session](src/AmazonCodecatalyst/Api/Session.cs)

<details>
<summary><code>Task&lt;ListDevEnvironmentSessionsResponse&gt; ListDevEnvironmentSessions(ListDevEnvironmentSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of active sessions for a Dev Environment in a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.ListDevEnvironmentSessions(new ListDevEnvironmentSessionsRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        DevEnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type ListDevEnvironmentSessionsResponse
}
catch (ApiException<ListDevEnvironmentSessionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.ListDevEnvironmentSessionsAsResult(new ListDevEnvironmentSessionsRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    DevEnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDevEnvironmentSessionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDevEnvironmentSessionsRequest](src/AmazonCodecatalyst/Requests/Session/ListDevEnvironmentSessionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDevEnvironmentSessionsResponse](src/AmazonCodecatalyst/Models/ListDevEnvironmentSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListDevEnvironmentSessionsError](src/AmazonCodecatalyst/Errors/ListDevEnvironmentSessionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDevEnvironmentSessionsResponse, ListDevEnvironmentSessionsError&gt;&gt; ListDevEnvironmentSessionsAsResult(ListDevEnvironmentSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDevEnvironmentSessionResponse&gt; StartDevEnvironmentSession(StartDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a session for a specified Dev Environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.StartDevEnvironmentSession(new StartDevEnvironmentSessionRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type StartDevEnvironmentSessionResponse
}
catch (ApiException<StartDevEnvironmentSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.StartDevEnvironmentSessionAsResult(new StartDevEnvironmentSessionRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartDevEnvironmentSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDevEnvironmentSessionRequest](src/AmazonCodecatalyst/Requests/Session/StartDevEnvironmentSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDevEnvironmentSessionResponse](src/AmazonCodecatalyst/Models/StartDevEnvironmentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StartDevEnvironmentSessionError](src/AmazonCodecatalyst/Errors/StartDevEnvironmentSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartDevEnvironmentSessionResponse, StartDevEnvironmentSessionError&gt;&gt; StartDevEnvironmentSessionAsResult(StartDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopDevEnvironmentSessionResponse&gt; StopDevEnvironmentSession(StopDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a session for a specified Dev Environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.StopDevEnvironmentSession(new StopDevEnvironmentSessionRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type StopDevEnvironmentSessionResponse
}
catch (ApiException<StopDevEnvironmentSessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.StopDevEnvironmentSessionAsResult(new StopDevEnvironmentSessionRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopDevEnvironmentSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDevEnvironmentSessionRequest](src/AmazonCodecatalyst/Requests/Session/StopDevEnvironmentSessionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopDevEnvironmentSessionResponse](src/AmazonCodecatalyst/Models/StopDevEnvironmentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StopDevEnvironmentSessionError](src/AmazonCodecatalyst/Errors/StopDevEnvironmentSessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopDevEnvironmentSessionResponse, StopDevEnvironmentSessionError&gt;&gt; StopDevEnvironmentSessionAsResult(StopDevEnvironmentSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;VerifySessionResponse&gt; VerifySession(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Verifies whether the calling user has a valid Amazon CodeCatalyst login and session. If successful, this returns the ID of the user in Amazon CodeCatalyst.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Session.VerifySession();
    // TODO: Handle 'response' of type VerifySessionResponse
}
catch (ApiException<VerifySessionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Session.VerifySessionAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type VerifySessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[VerifySessionResponse](src/AmazonCodecatalyst/Models/VerifySessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[VerifySessionError](src/AmazonCodecatalyst/Errors/VerifySessionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VerifySessionResponse, VerifySessionError&gt;&gt; VerifySessionAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Spaces

> Source: [Spaces](src/AmazonCodecatalyst/Api/Spaces.cs)

<details>
<summary><code>Task&lt;CreateDevEnvironmentResponse&gt; CreateDevEnvironment2(CreateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Dev Environment in Amazon CodeCatalyst, a cloud-based development environment that you can use to quickly work on the code stored in the source repositories of your project. When created in the Amazon CodeCatalyst console, by default a Dev Environment is configured to have a 2 core processor, 4GB of RAM, and 16GB of persistent storage. None of these defaults apply to a Dev Environment created programmatically.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.CreateDevEnvironment2(new CreateDevEnvironment2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type CreateDevEnvironmentResponse
}
catch (ApiException<CreateDevEnvironment2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.CreateDevEnvironment2AsResult(new CreateDevEnvironment2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDevEnvironment2Request](src/AmazonCodecatalyst/Requests/Spaces/CreateDevEnvironment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDevEnvironmentResponse](src/AmazonCodecatalyst/Models/CreateDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[CreateDevEnvironment2Error](src/AmazonCodecatalyst/Errors/CreateDevEnvironment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDevEnvironmentResponse, CreateDevEnvironment2Error&gt;&gt; CreateDevEnvironment2AsResult(CreateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateProjectResponse&gt; CreateProject(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a project in a specified space.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.CreateProject(new CreateProjectRequest { SpaceName = "some example string" });
    // TODO: Handle 'response' of type CreateProjectResponse
}
catch (ApiException<CreateProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.CreateProjectAsResult(new CreateProjectRequest { SpaceName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateProjectRequest](src/AmazonCodecatalyst/Requests/Spaces/CreateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateProjectResponse](src/AmazonCodecatalyst/Models/CreateProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[CreateProjectError](src/AmazonCodecatalyst/Errors/CreateProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateProjectResponse, CreateProjectError&gt;&gt; CreateProjectAsResult(CreateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSourceRepositoryResponse&gt; CreateSourceRepository(CreateSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an empty Git-based source repository in a specified project. The repository is created with an initial empty commit with a default branch named main.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.CreateSourceRepository(new CreateSourceRepositoryRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type CreateSourceRepositoryResponse
}
catch (ApiException<CreateSourceRepositoryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.CreateSourceRepositoryAsResult(new CreateSourceRepositoryRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSourceRepositoryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSourceRepositoryRequest](src/AmazonCodecatalyst/Requests/Spaces/CreateSourceRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSourceRepositoryResponse](src/AmazonCodecatalyst/Models/CreateSourceRepositoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[CreateSourceRepositoryError](src/AmazonCodecatalyst/Errors/CreateSourceRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSourceRepositoryResponse, CreateSourceRepositoryError&gt;&gt; CreateSourceRepositoryAsResult(CreateSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateSourceRepositoryBranchResponse&gt; CreateSourceRepositoryBranch(CreateSourceRepositoryBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a branch in a specified source repository in Amazon CodeCatalyst. This API only creates a branch in a source repository hosted in Amazon CodeCatalyst. You cannot use this API to create a branch in a linked repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.CreateSourceRepositoryBranch(new CreateSourceRepositoryBranchRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        SourceRepositoryName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type CreateSourceRepositoryBranchResponse
}
catch (ApiException<CreateSourceRepositoryBranchError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.CreateSourceRepositoryBranchAsResult(new CreateSourceRepositoryBranchRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    SourceRepositoryName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateSourceRepositoryBranchResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSourceRepositoryBranchRequest](src/AmazonCodecatalyst/Requests/Spaces/CreateSourceRepositoryBranchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateSourceRepositoryBranchResponse](src/AmazonCodecatalyst/Models/CreateSourceRepositoryBranchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[CreateSourceRepositoryBranchError](src/AmazonCodecatalyst/Errors/CreateSourceRepositoryBranchError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateSourceRepositoryBranchResponse, CreateSourceRepositoryBranchError&gt;&gt; CreateSourceRepositoryBranchAsResult(CreateSourceRepositoryBranchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteDevEnvironmentResponse&gt; DeleteDevEnvironment2(DeleteDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a Dev Environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.DeleteDevEnvironment2(new DeleteDevEnvironment2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDevEnvironmentResponse
}
catch (ApiException<DeleteDevEnvironment2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.DeleteDevEnvironment2AsResult(new DeleteDevEnvironment2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDevEnvironment2Request](src/AmazonCodecatalyst/Requests/Spaces/DeleteDevEnvironment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDevEnvironmentResponse](src/AmazonCodecatalyst/Models/DeleteDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[DeleteDevEnvironment2Error](src/AmazonCodecatalyst/Errors/DeleteDevEnvironment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteDevEnvironmentResponse, DeleteDevEnvironment2Error&gt;&gt; DeleteDevEnvironment2AsResult(DeleteDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteProjectResponse&gt; DeleteProject(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a project in a space.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.DeleteProject(new DeleteProjectRequest
    {
        SpaceName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteProjectResponse
}
catch (ApiException<DeleteProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.DeleteProjectAsResult(new DeleteProjectRequest
{
    SpaceName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteProjectRequest](src/AmazonCodecatalyst/Requests/Spaces/DeleteProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteProjectResponse](src/AmazonCodecatalyst/Models/DeleteProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[DeleteProjectError](src/AmazonCodecatalyst/Errors/DeleteProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteProjectResponse, DeleteProjectError&gt;&gt; DeleteProjectAsResult(DeleteProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteSourceRepositoryResponse&gt; DeleteSourceRepository(DeleteSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a source repository in Amazon CodeCatalyst. You cannot use this API to delete a linked repository. It can only be used to delete a Amazon CodeCatalyst source repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.DeleteSourceRepository(new DeleteSourceRepositoryRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type DeleteSourceRepositoryResponse
}
catch (ApiException<DeleteSourceRepositoryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.DeleteSourceRepositoryAsResult(new DeleteSourceRepositoryRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteSourceRepositoryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSourceRepositoryRequest](src/AmazonCodecatalyst/Requests/Spaces/DeleteSourceRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteSourceRepositoryResponse](src/AmazonCodecatalyst/Models/DeleteSourceRepositoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[DeleteSourceRepositoryError](src/AmazonCodecatalyst/Errors/DeleteSourceRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteSourceRepositoryResponse, DeleteSourceRepositoryError&gt;&gt; DeleteSourceRepositoryAsResult(DeleteSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DeleteSpaceResponse&gt; DeleteSpace(DeleteSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a space. Deleting a space cannot be undone. Additionally, since space names must be unique across Amazon CodeCatalyst, you cannot reuse names of deleted spaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.DeleteSpace(new DeleteSpaceRequest { Name = "some example string" });
    // TODO: Handle 'response' of type DeleteSpaceResponse
}
catch (ApiException<DeleteSpaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.DeleteSpaceAsResult(new DeleteSpaceRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeleteSpaceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSpaceRequest](src/AmazonCodecatalyst/Requests/Spaces/DeleteSpaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteSpaceResponse](src/AmazonCodecatalyst/Models/DeleteSpaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[DeleteSpaceError](src/AmazonCodecatalyst/Errors/DeleteSpaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeleteSpaceResponse, DeleteSpaceError&gt;&gt; DeleteSpaceAsResult(DeleteSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDevEnvironmentResponse&gt; GetDevEnvironment2(GetDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a Dev Environment for a source repository in a project. Dev Environments are specific to the user who creates them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.GetDevEnvironment2(new GetDevEnvironment2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type GetDevEnvironmentResponse
}
catch (ApiException<GetDevEnvironment2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.GetDevEnvironment2AsResult(new GetDevEnvironment2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDevEnvironment2Request](src/AmazonCodecatalyst/Requests/Spaces/GetDevEnvironment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDevEnvironmentResponse](src/AmazonCodecatalyst/Models/GetDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetDevEnvironment2Error](src/AmazonCodecatalyst/Errors/GetDevEnvironment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDevEnvironmentResponse, GetDevEnvironment2Error&gt;&gt; GetDevEnvironment2AsResult(GetDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetProjectResponse&gt; GetProject(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.GetProject(new GetProjectRequest
    {
        SpaceName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetProjectResponse
}
catch (ApiException<GetProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.GetProjectAsResult(new GetProjectRequest
{
    SpaceName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProjectRequest](src/AmazonCodecatalyst/Requests/Spaces/GetProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetProjectResponse](src/AmazonCodecatalyst/Models/GetProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetProjectError](src/AmazonCodecatalyst/Errors/GetProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetProjectResponse, GetProjectError&gt;&gt; GetProjectAsResult(GetProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSourceRepositoryResponse&gt; GetSourceRepository(GetSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a source repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.GetSourceRepository(new GetSourceRepositoryRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type GetSourceRepositoryResponse
}
catch (ApiException<GetSourceRepositoryError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.GetSourceRepositoryAsResult(new GetSourceRepositoryRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSourceRepositoryResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSourceRepositoryRequest](src/AmazonCodecatalyst/Requests/Spaces/GetSourceRepositoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSourceRepositoryResponse](src/AmazonCodecatalyst/Models/GetSourceRepositoryResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetSourceRepositoryError](src/AmazonCodecatalyst/Errors/GetSourceRepositoryError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSourceRepositoryResponse, GetSourceRepositoryError&gt;&gt; GetSourceRepositoryAsResult(GetSourceRepositoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSourceRepositoryCloneUrlsResponse&gt; GetSourceRepositoryCloneUrls(GetSourceRepositoryCloneUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the URLs that can be used with a Git client to clone a source repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.GetSourceRepositoryCloneUrls(new GetSourceRepositoryCloneUrlsRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        SourceRepositoryName = "some example string",
    });
    // TODO: Handle 'response' of type GetSourceRepositoryCloneUrlsResponse
}
catch (ApiException<GetSourceRepositoryCloneUrlsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.GetSourceRepositoryCloneUrlsAsResult(new GetSourceRepositoryCloneUrlsRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    SourceRepositoryName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSourceRepositoryCloneUrlsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSourceRepositoryCloneUrlsRequest](src/AmazonCodecatalyst/Requests/Spaces/GetSourceRepositoryCloneUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSourceRepositoryCloneUrlsResponse](src/AmazonCodecatalyst/Models/GetSourceRepositoryCloneUrlsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetSourceRepositoryCloneUrlsError](src/AmazonCodecatalyst/Errors/GetSourceRepositoryCloneUrlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSourceRepositoryCloneUrlsResponse, GetSourceRepositoryCloneUrlsError&gt;&gt; GetSourceRepositoryCloneUrlsAsResult(GetSourceRepositoryCloneUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSpaceResponse&gt; GetSpace(GetSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an space.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.GetSpace(new GetSpaceRequest { Name = "some example string" });
    // TODO: Handle 'response' of type GetSpaceResponse
}
catch (ApiException<GetSpaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.GetSpaceAsResult(new GetSpaceRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSpaceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpaceRequest](src/AmazonCodecatalyst/Requests/Spaces/GetSpaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSpaceResponse](src/AmazonCodecatalyst/Models/GetSpaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetSpaceError](src/AmazonCodecatalyst/Errors/GetSpaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSpaceResponse, GetSpaceError&gt;&gt; GetSpaceAsResult(GetSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetSubscriptionResponse&gt; GetSubscription(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the Amazon Web Services account used for billing purposes and the billing plan for the space.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.GetSubscription(new GetSubscriptionRequest
    {
        SpaceName = "some example string",
    });
    // TODO: Handle 'response' of type GetSubscriptionResponse
}
catch (ApiException<GetSubscriptionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.GetSubscriptionAsResult(new GetSubscriptionRequest
{
    SpaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSubscriptionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionRequest](src/AmazonCodecatalyst/Requests/Spaces/GetSubscriptionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSubscriptionResponse](src/AmazonCodecatalyst/Models/GetSubscriptionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetSubscriptionError](src/AmazonCodecatalyst/Errors/GetSubscriptionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSubscriptionResponse, GetSubscriptionError&gt;&gt; GetSubscriptionAsResult(GetSubscriptionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDevEnvironmentSessionsResponse&gt; ListDevEnvironmentSessions2(ListDevEnvironmentSessions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of active sessions for a Dev Environment in a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListDevEnvironmentSessions2(new ListDevEnvironmentSessions2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        DevEnvironmentId = "some example string",
    });
    // TODO: Handle 'response' of type ListDevEnvironmentSessionsResponse
}
catch (ApiException<ListDevEnvironmentSessions2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListDevEnvironmentSessions2AsResult(new ListDevEnvironmentSessions2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    DevEnvironmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDevEnvironmentSessionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDevEnvironmentSessions2Request](src/AmazonCodecatalyst/Requests/Spaces/ListDevEnvironmentSessions2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDevEnvironmentSessionsResponse](src/AmazonCodecatalyst/Models/ListDevEnvironmentSessionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListDevEnvironmentSessions2Error](src/AmazonCodecatalyst/Errors/ListDevEnvironmentSessions2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDevEnvironmentSessionsResponse, ListDevEnvironmentSessions2Error&gt;&gt; ListDevEnvironmentSessions2AsResult(ListDevEnvironmentSessions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDevEnvironmentsResponse&gt; ListDevEnvironments2(ListDevEnvironments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of Dev Environments in a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListDevEnvironments2(new ListDevEnvironments2Request
    {
        SpaceName = "some example string",
    });
    // TODO: Handle 'response' of type ListDevEnvironmentsResponse
}
catch (ApiException<ListDevEnvironments2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListDevEnvironments2AsResult(new ListDevEnvironments2Request
{
    SpaceName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDevEnvironmentsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDevEnvironments2Request](src/AmazonCodecatalyst/Requests/Spaces/ListDevEnvironments2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDevEnvironmentsResponse](src/AmazonCodecatalyst/Models/ListDevEnvironmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListDevEnvironments2Error](src/AmazonCodecatalyst/Errors/ListDevEnvironments2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDevEnvironmentsResponse, ListDevEnvironments2Error&gt;&gt; ListDevEnvironments2AsResult(ListDevEnvironments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEventLogsResponse&gt; ListEventLogs(ListEventLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of events that occurred during a specific time in a space. You can use these events to audit user and system activity in a space. For more information, see Monitoring in the Amazon CodeCatalyst User Guide. ListEventLogs guarantees events for the last 30 days in a given space. You can also view and retrieve a list of management events over the last 90 days for Amazon CodeCatalyst in the CloudTrail console by viewing Event history, or by creating a trail to create and maintain a record of events that extends past 90 days. For more information, see Working with CloudTrail Event History and Working with CloudTrail trails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListEventLogs(new ListEventLogsRequest { SpaceName = "some example string" });
    // TODO: Handle 'response' of type ListEventLogsResponse
}
catch (ApiException<ListEventLogsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListEventLogsAsResult(new ListEventLogsRequest { SpaceName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEventLogsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventLogsRequest](src/AmazonCodecatalyst/Requests/Spaces/ListEventLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEventLogsResponse](src/AmazonCodecatalyst/Models/ListEventLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListEventLogsError](src/AmazonCodecatalyst/Errors/ListEventLogsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEventLogsResponse, ListEventLogsError&gt;&gt; ListEventLogsAsResult(ListEventLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListProjectsResponse&gt; ListProjects(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of projects.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListProjects(new ListProjectsRequest { SpaceName = "some example string" });
    // TODO: Handle 'response' of type ListProjectsResponse
}
catch (ApiException<ListProjectsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListProjectsAsResult(new ListProjectsRequest { SpaceName = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListProjectsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListProjectsRequest](src/AmazonCodecatalyst/Requests/Spaces/ListProjectsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListProjectsResponse](src/AmazonCodecatalyst/Models/ListProjectsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListProjectsError](src/AmazonCodecatalyst/Errors/ListProjectsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListProjectsResponse, ListProjectsError&gt;&gt; ListProjectsAsResult(ListProjectsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSourceRepositoriesResponse&gt; ListSourceRepositories(ListSourceRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of source repositories in a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListSourceRepositories(new ListSourceRepositoriesRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type ListSourceRepositoriesResponse
}
catch (ApiException<ListSourceRepositoriesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListSourceRepositoriesAsResult(new ListSourceRepositoriesRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSourceRepositoriesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSourceRepositoriesRequest](src/AmazonCodecatalyst/Requests/Spaces/ListSourceRepositoriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSourceRepositoriesResponse](src/AmazonCodecatalyst/Models/ListSourceRepositoriesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListSourceRepositoriesError](src/AmazonCodecatalyst/Errors/ListSourceRepositoriesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSourceRepositoriesResponse, ListSourceRepositoriesError&gt;&gt; ListSourceRepositoriesAsResult(ListSourceRepositoriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSourceRepositoryBranchesResponse&gt; ListSourceRepositoryBranches(ListSourceRepositoryBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of branches in a specified source repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListSourceRepositoryBranches(new ListSourceRepositoryBranchesRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        SourceRepositoryName = "some example string",
    });
    // TODO: Handle 'response' of type ListSourceRepositoryBranchesResponse
}
catch (ApiException<ListSourceRepositoryBranchesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListSourceRepositoryBranchesAsResult(new ListSourceRepositoryBranchesRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    SourceRepositoryName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSourceRepositoryBranchesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSourceRepositoryBranchesRequest](src/AmazonCodecatalyst/Requests/Spaces/ListSourceRepositoryBranchesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSourceRepositoryBranchesResponse](src/AmazonCodecatalyst/Models/ListSourceRepositoryBranchesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListSourceRepositoryBranchesError](src/AmazonCodecatalyst/Errors/ListSourceRepositoryBranchesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSourceRepositoryBranchesResponse, ListSourceRepositoryBranchesError&gt;&gt; ListSourceRepositoryBranchesAsResult(ListSourceRepositoryBranchesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListSpacesResponse&gt; ListSpaces(ListSpacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of spaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.ListSpaces(new ListSpacesRequest());
    // TODO: Handle 'response' of type ListSpacesResponse
}
catch (ApiException<ListSpacesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.ListSpacesAsResult(new ListSpacesRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListSpacesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListSpacesRequest](src/AmazonCodecatalyst/Requests/Spaces/ListSpacesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListSpacesResponse](src/AmazonCodecatalyst/Models/ListSpacesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListSpacesError](src/AmazonCodecatalyst/Errors/ListSpacesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListSpacesResponse, ListSpacesError&gt;&gt; ListSpacesAsResult(ListSpacesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDevEnvironmentResponse&gt; StartDevEnvironment(StartDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a specified Dev Environment and puts it into an active state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.StartDevEnvironment(new StartDevEnvironmentRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type StartDevEnvironmentResponse
}
catch (ApiException<StartDevEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.StartDevEnvironmentAsResult(new StartDevEnvironmentRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDevEnvironmentRequest](src/AmazonCodecatalyst/Requests/Spaces/StartDevEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDevEnvironmentResponse](src/AmazonCodecatalyst/Models/StartDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StartDevEnvironmentError](src/AmazonCodecatalyst/Errors/StartDevEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartDevEnvironmentResponse, StartDevEnvironmentError&gt;&gt; StartDevEnvironmentAsResult(StartDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartDevEnvironmentSessionResponse&gt; StartDevEnvironmentSession2(StartDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts a session for a specified Dev Environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.StartDevEnvironmentSession2(new StartDevEnvironmentSession2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type StartDevEnvironmentSessionResponse
}
catch (ApiException<StartDevEnvironmentSession2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.StartDevEnvironmentSession2AsResult(new StartDevEnvironmentSession2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartDevEnvironmentSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDevEnvironmentSession2Request](src/AmazonCodecatalyst/Requests/Spaces/StartDevEnvironmentSession2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartDevEnvironmentSessionResponse](src/AmazonCodecatalyst/Models/StartDevEnvironmentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StartDevEnvironmentSession2Error](src/AmazonCodecatalyst/Errors/StartDevEnvironmentSession2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartDevEnvironmentSessionResponse, StartDevEnvironmentSession2Error&gt;&gt; StartDevEnvironmentSession2AsResult(StartDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopDevEnvironmentResponse&gt; StopDevEnvironment(StopDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Pauses a specified Dev Environment and places it in a non-running state. Stopped Dev Environments do not consume compute minutes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.StopDevEnvironment(new StopDevEnvironmentRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type StopDevEnvironmentResponse
}
catch (ApiException<StopDevEnvironmentError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.StopDevEnvironmentAsResult(new StopDevEnvironmentRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDevEnvironmentRequest](src/AmazonCodecatalyst/Requests/Spaces/StopDevEnvironmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopDevEnvironmentResponse](src/AmazonCodecatalyst/Models/StopDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StopDevEnvironmentError](src/AmazonCodecatalyst/Errors/StopDevEnvironmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopDevEnvironmentResponse, StopDevEnvironmentError&gt;&gt; StopDevEnvironmentAsResult(StopDevEnvironmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopDevEnvironmentSessionResponse&gt; StopDevEnvironmentSession2(StopDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops a session for a specified Dev Environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.StopDevEnvironmentSession2(new StopDevEnvironmentSession2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
        SessionId = "some example string",
    });
    // TODO: Handle 'response' of type StopDevEnvironmentSessionResponse
}
catch (ApiException<StopDevEnvironmentSession2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.StopDevEnvironmentSession2AsResult(new StopDevEnvironmentSession2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
    SessionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopDevEnvironmentSessionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopDevEnvironmentSession2Request](src/AmazonCodecatalyst/Requests/Spaces/StopDevEnvironmentSession2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopDevEnvironmentSessionResponse](src/AmazonCodecatalyst/Models/StopDevEnvironmentSessionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StopDevEnvironmentSession2Error](src/AmazonCodecatalyst/Errors/StopDevEnvironmentSession2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopDevEnvironmentSessionResponse, StopDevEnvironmentSession2Error&gt;&gt; StopDevEnvironmentSession2AsResult(StopDevEnvironmentSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDevEnvironmentResponse&gt; UpdateDevEnvironment2(UpdateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes one or more values for a Dev Environment. Updating certain values of the Dev Environment will cause a restart.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.UpdateDevEnvironment2(new UpdateDevEnvironment2Request
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type UpdateDevEnvironmentResponse
}
catch (ApiException<UpdateDevEnvironment2Error> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.UpdateDevEnvironment2AsResult(new UpdateDevEnvironment2Request
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    Id = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDevEnvironmentResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDevEnvironment2Request](src/AmazonCodecatalyst/Requests/Spaces/UpdateDevEnvironment2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDevEnvironmentResponse](src/AmazonCodecatalyst/Models/UpdateDevEnvironmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[UpdateDevEnvironment2Error](src/AmazonCodecatalyst/Errors/UpdateDevEnvironment2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDevEnvironmentResponse, UpdateDevEnvironment2Error&gt;&gt; UpdateDevEnvironment2AsResult(UpdateDevEnvironment2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateProjectResponse&gt; UpdateProject(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes one or more values for a project.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.UpdateProject(new UpdateProjectRequest
    {
        SpaceName = "some example string",
        Name = "some example string",
    });
    // TODO: Handle 'response' of type UpdateProjectResponse
}
catch (ApiException<UpdateProjectError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.UpdateProjectAsResult(new UpdateProjectRequest
{
    SpaceName = "some example string",
    Name = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateProjectResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProjectRequest](src/AmazonCodecatalyst/Requests/Spaces/UpdateProjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateProjectResponse](src/AmazonCodecatalyst/Models/UpdateProjectResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[UpdateProjectError](src/AmazonCodecatalyst/Errors/UpdateProjectError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateProjectResponse, UpdateProjectError&gt;&gt; UpdateProjectAsResult(UpdateProjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSpaceResponse&gt; UpdateSpace(UpdateSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes one or more values for a space.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Spaces.UpdateSpace(new UpdateSpaceRequest { Name = "some example string" });
    // TODO: Handle 'response' of type UpdateSpaceResponse
}
catch (ApiException<UpdateSpaceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Spaces.UpdateSpaceAsResult(new UpdateSpaceRequest { Name = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSpaceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSpaceRequest](src/AmazonCodecatalyst/Requests/Spaces/UpdateSpaceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSpaceResponse](src/AmazonCodecatalyst/Models/UpdateSpaceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[UpdateSpaceError](src/AmazonCodecatalyst/Errors/UpdateSpaceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSpaceResponse, UpdateSpaceError&gt;&gt; UpdateSpaceAsResult(UpdateSpaceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserDetails

> Source: [UserDetails](src/AmazonCodecatalyst/Api/UserDetails.cs)

<details>
<summary><code>Task&lt;GetUserDetailsResponse&gt; GetUserDetails(GetUserDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a user.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.UserDetails.GetUserDetails(new GetUserDetailsRequest());
    // TODO: Handle 'response' of type GetUserDetailsResponse
}
catch (ApiException<GetUserDetailsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserDetails.GetUserDetailsAsResult(new GetUserDetailsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetUserDetailsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserDetailsRequest](src/AmazonCodecatalyst/Requests/UserDetails/GetUserDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetUserDetailsResponse](src/AmazonCodecatalyst/Models/GetUserDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetUserDetailsError](src/AmazonCodecatalyst/Errors/GetUserDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetUserDetailsResponse, GetUserDetailsError&gt;&gt; GetUserDetailsAsResult(GetUserDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Workflowruns

> Source: [Workflowruns](src/AmazonCodecatalyst/Api/Workflowruns.cs)

<details>
<summary><code>Task&lt;GetWorkflowRunResponse&gt; GetWorkflowRun(GetWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specified run of a workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflowruns.GetWorkflowRun(new GetWorkflowRunRequest
    {
        SpaceName = "some example string",
        Id = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type GetWorkflowRunResponse
}
catch (ApiException<GetWorkflowRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflowruns.GetWorkflowRunAsResult(new GetWorkflowRunRequest
{
    SpaceName = "some example string",
    Id = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetWorkflowRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetWorkflowRunRequest](src/AmazonCodecatalyst/Requests/Workflowruns/GetWorkflowRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetWorkflowRunResponse](src/AmazonCodecatalyst/Models/GetWorkflowRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[GetWorkflowRunError](src/AmazonCodecatalyst/Errors/GetWorkflowRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetWorkflowRunResponse, GetWorkflowRunError&gt;&gt; GetWorkflowRunAsResult(GetWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListWorkflowRunsResponse&gt; ListWorkflowRuns(ListWorkflowRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of workflow runs of a specified workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflowruns.ListWorkflowRuns(new ListWorkflowRunsRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
    });
    // TODO: Handle 'response' of type ListWorkflowRunsResponse
}
catch (ApiException<ListWorkflowRunsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflowruns.ListWorkflowRunsAsResult(new ListWorkflowRunsRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListWorkflowRunsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWorkflowRunsRequest](src/AmazonCodecatalyst/Requests/Workflowruns/ListWorkflowRunsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListWorkflowRunsResponse](src/AmazonCodecatalyst/Models/ListWorkflowRunsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[ListWorkflowRunsError](src/AmazonCodecatalyst/Errors/ListWorkflowRunsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListWorkflowRunsResponse, ListWorkflowRunsError&gt;&gt; ListWorkflowRunsAsResult(ListWorkflowRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartWorkflowRunResponse&gt; StartWorkflowRun(StartWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Begins a run of a specified workflow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Workflowruns.StartWorkflowRun(new StartWorkflowRunRequest
    {
        SpaceName = "some example string",
        ProjectName = "some example string",
        WorkflowId = "some example string",
    });
    // TODO: Handle 'response' of type StartWorkflowRunResponse
}
catch (ApiException<StartWorkflowRunError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Workflowruns.StartWorkflowRunAsResult(new StartWorkflowRunRequest
{
    SpaceName = "some example string",
    ProjectName = "some example string",
    WorkflowId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartWorkflowRunResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartWorkflowRunRequest](src/AmazonCodecatalyst/Requests/Workflowruns/StartWorkflowRunRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartWorkflowRunResponse](src/AmazonCodecatalyst/Models/StartWorkflowRunResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCodecatalyst/Core/Exceptions/ApiException.cs)&lt;[StartWorkflowRunError](src/AmazonCodecatalyst/Errors/StartWorkflowRunError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartWorkflowRunResponse, StartWorkflowRunError&gt;&gt; StartWorkflowRunAsResult(StartWorkflowRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

