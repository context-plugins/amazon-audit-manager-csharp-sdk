# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonAuditManagerClient](src/AmazonAuditManager/AmazonAuditManagerClient.cs)

## Account

> Source: [Account](src/AmazonAuditManager/Api/Account.cs)

<details>
<summary><code>Task&lt;DeregisterAccountResponse&gt; DeregisterAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deregisters an account in Audit Manager. Before you deregister, you can use the UpdateSettings API operation to set your preferred data retention policy. By default, Audit Manager retains your data. If you want to delete your data, you can use the DeregistrationPolicy attribute to request the deletion of your data. For more information about data retention, see Data Protection in the Audit Manager User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.DeregisterAccount();
    // TODO: Handle 'response' of type DeregisterAccountResponse
}
catch (ApiException<DeregisterAccountError> ex)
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
var result = await client.Account.DeregisterAccountAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DeregisterAccountResponse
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

**OnSuccess**: <code>[DeregisterAccountResponse](src/AmazonAuditManager/Models/DeregisterAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeregisterAccountError](src/AmazonAuditManager/Errors/DeregisterAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DeregisterAccountResponse, DeregisterAccountError&gt;&gt; DeregisterAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeregisterOrganizationAdminAccount(DeregisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified Amazon Web Services account as a delegated administrator for Audit Manager. When you remove a delegated administrator from your Audit Manager settings, you continue to have access to the evidence that you previously collected under that account. This is also the case when you deregister a delegated administrator from Organizations. However, Audit Manager stops collecting and attaching evidence to that delegated administrator account moving forward. Keep in mind the following cleanup task if you use evidence finder: Before you use your management account to remove a delegated administrator, make sure that the current delegated administrator account signs in to Audit Manager and disables evidence finder first. Disabling evidence finder automatically deletes the event data store that was created in their account when they enabled evidence finder. If this task isn’t completed, the event data store remains in their account. In this case, we recommend that the original delegated administrator goes to CloudTrail Lake and manually deletes the event data store. This cleanup task is necessary to ensure that you don't end up with multiple event data stores. Audit Manager

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.DeregisterOrganizationAdminAccount(
        new DeregisterOrganizationAdminAccountRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeregisterOrganizationAdminAccountError> ex)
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
var result = await client.Account.DeregisterOrganizationAdminAccountAsResult(
    new DeregisterOrganizationAdminAccountRequest());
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

<code>[DeregisterOrganizationAdminAccountRequest](src/AmazonAuditManager/Requests/Account/DeregisterOrganizationAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeregisterOrganizationAdminAccountError](src/AmazonAuditManager/Errors/DeregisterOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeregisterOrganizationAdminAccountError&gt;&gt; DeregisterOrganizationAdminAccountAsResult(DeregisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAccountStatusResponse&gt; GetAccountStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the registration status of an account in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.GetAccountStatus();
    // TODO: Handle 'response' of type GetAccountStatusResponse
}
catch (ApiException<GetAccountStatusError> ex)
{
    if (ex.Error.TryGetInternalServerException(out var error))
    {
        // TODO: Handle 'error' of type InternalServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Account.GetAccountStatusAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAccountStatusResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetInternalServerException(out var payload))
    {
        // TODO: Handle 'payload' of type InternalServerException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAccountStatusResponse](src/AmazonAuditManager/Models/GetAccountStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetAccountStatusError](src/AmazonAuditManager/Errors/GetAccountStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAccountStatusResponse, GetAccountStatusError&gt;&gt; GetAccountStatusAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetOrganizationAdminAccountResponse&gt; GetOrganizationAdminAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the name of the delegated Amazon Web Services administrator account for a specified organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.GetOrganizationAdminAccount();
    // TODO: Handle 'response' of type GetOrganizationAdminAccountResponse
}
catch (ApiException<GetOrganizationAdminAccountError> ex)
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
var result = await client.Account.GetOrganizationAdminAccountAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetOrganizationAdminAccountResponse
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

**OnSuccess**: <code>[GetOrganizationAdminAccountResponse](src/AmazonAuditManager/Models/GetOrganizationAdminAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetOrganizationAdminAccountError](src/AmazonAuditManager/Errors/GetOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetOrganizationAdminAccountResponse, GetOrganizationAdminAccountError&gt;&gt; GetOrganizationAdminAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterAccountResponse&gt; RegisterAccount(RegisterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables Audit Manager for the specified Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.RegisterAccount(new RegisterAccountRequest());
    // TODO: Handle 'response' of type RegisterAccountResponse
}
catch (ApiException<RegisterAccountError> ex)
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
var result = await client.Account.RegisterAccountAsResult(new RegisterAccountRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterAccountResponse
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

<code>[RegisterAccountRequest](src/AmazonAuditManager/Requests/Account/RegisterAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterAccountResponse](src/AmazonAuditManager/Models/RegisterAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[RegisterAccountError](src/AmazonAuditManager/Errors/RegisterAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterAccountResponse, RegisterAccountError&gt;&gt; RegisterAccountAsResult(RegisterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterOrganizationAdminAccountResponse&gt; RegisterOrganizationAdminAccount(RegisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables an Amazon Web Services account within the organization as the delegated administrator for Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.RegisterOrganizationAdminAccount(new RegisterOrganizationAdminAccountRequest());
    // TODO: Handle 'response' of type RegisterOrganizationAdminAccountResponse
}
catch (ApiException<RegisterOrganizationAdminAccountError> ex)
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
var result = await client.Account.RegisterOrganizationAdminAccountAsResult(
    new RegisterOrganizationAdminAccountRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterOrganizationAdminAccountResponse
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

<code>[RegisterOrganizationAdminAccountRequest](src/AmazonAuditManager/Requests/Account/RegisterOrganizationAdminAccountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterOrganizationAdminAccountResponse](src/AmazonAuditManager/Models/RegisterOrganizationAdminAccountResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[RegisterOrganizationAdminAccountError](src/AmazonAuditManager/Errors/RegisterOrganizationAdminAccountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterOrganizationAdminAccountResponse, RegisterOrganizationAdminAccountError&gt;&gt; RegisterOrganizationAdminAccountAsResult(RegisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Assessmentframeworksharerequests

> Source: [Assessmentframeworksharerequests](src/AmazonAuditManager/Api/Assessmentframeworksharerequests.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAssessmentFrameworkShare(DeleteAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a share request for a custom framework in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessmentframeworksharerequests.DeleteAssessmentFrameworkShare(
        new DeleteAssessmentFrameworkShareRequest
        {
            RequestId = "some example string",
            RequestType = RequestType.Sent,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAssessmentFrameworkShareError> ex)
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
var result = await client.Assessmentframeworksharerequests.DeleteAssessmentFrameworkShareAsResult(
    new DeleteAssessmentFrameworkShareRequest { RequestId = "some example string", RequestType = RequestType.Sent });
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

<code>[DeleteAssessmentFrameworkShareRequest](src/AmazonAuditManager/Requests/Assessmentframeworksharerequests/DeleteAssessmentFrameworkShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentFrameworkShareError](src/AmazonAuditManager/Errors/DeleteAssessmentFrameworkShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAssessmentFrameworkShareError&gt;&gt; DeleteAssessmentFrameworkShareAsResult(DeleteAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssessmentFrameworkShareRequestsResponse&gt; ListAssessmentFrameworkShareRequests(ListAssessmentFrameworkShareRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of sent or received share requests for custom frameworks in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessmentframeworksharerequests.ListAssessmentFrameworkShareRequests(
        new ListAssessmentFrameworkShareRequestsRequest { RequestType = RequestType.Sent });
    // TODO: Handle 'response' of type ListAssessmentFrameworkShareRequestsResponse
}
catch (ApiException<ListAssessmentFrameworkShareRequestsError> ex)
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
var result = await client.Assessmentframeworksharerequests.ListAssessmentFrameworkShareRequestsAsResult(
    new ListAssessmentFrameworkShareRequestsRequest { RequestType = RequestType.Sent });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssessmentFrameworkShareRequestsResponse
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

<code>[ListAssessmentFrameworkShareRequestsRequest](src/AmazonAuditManager/Requests/Assessmentframeworksharerequests/ListAssessmentFrameworkShareRequestsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssessmentFrameworkShareRequestsResponse](src/AmazonAuditManager/Models/ListAssessmentFrameworkShareRequestsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentFrameworkShareRequestsError](src/AmazonAuditManager/Errors/ListAssessmentFrameworkShareRequestsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssessmentFrameworkShareRequestsResponse, ListAssessmentFrameworkShareRequestsError&gt;&gt; ListAssessmentFrameworkShareRequestsAsResult(ListAssessmentFrameworkShareRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssessmentFrameworkShareResponse&gt; UpdateAssessmentFrameworkShare(UpdateAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a share request for a custom framework in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessmentframeworksharerequests.UpdateAssessmentFrameworkShare(
        new UpdateAssessmentFrameworkShareRequest { RequestId = "some example string" });
    // TODO: Handle 'response' of type UpdateAssessmentFrameworkShareResponse
}
catch (ApiException<UpdateAssessmentFrameworkShareError> ex)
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
var result = await client.Assessmentframeworksharerequests.UpdateAssessmentFrameworkShareAsResult(
    new UpdateAssessmentFrameworkShareRequest { RequestId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssessmentFrameworkShareResponse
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

<code>[UpdateAssessmentFrameworkShareRequest](src/AmazonAuditManager/Requests/Assessmentframeworksharerequests/UpdateAssessmentFrameworkShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssessmentFrameworkShareResponse](src/AmazonAuditManager/Models/UpdateAssessmentFrameworkShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentFrameworkShareError](src/AmazonAuditManager/Errors/UpdateAssessmentFrameworkShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssessmentFrameworkShareResponse, UpdateAssessmentFrameworkShareError&gt;&gt; UpdateAssessmentFrameworkShareAsResult(UpdateAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Assessments

> Source: [Assessments](src/AmazonAuditManager/Api/Assessments.cs)

<details>
<summary><code>Task&lt;CreateAssessmentResponse&gt; CreateAssessment(CreateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessments.CreateAssessment(new CreateAssessmentRequest());
    // TODO: Handle 'response' of type CreateAssessmentResponse
}
catch (ApiException<CreateAssessmentError> ex)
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
var result = await client.Assessments.CreateAssessmentAsResult(new CreateAssessmentRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAssessmentResponse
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

<code>[CreateAssessmentRequest](src/AmazonAuditManager/Requests/Assessments/CreateAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssessmentResponse](src/AmazonAuditManager/Models/CreateAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[CreateAssessmentError](src/AmazonAuditManager/Errors/CreateAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAssessmentResponse, CreateAssessmentError&gt;&gt; CreateAssessmentAsResult(CreateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAssessment(DeleteAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessments.DeleteAssessment(new DeleteAssessmentRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAssessmentError> ex)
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
var result = await client.Assessments.DeleteAssessmentAsResult(new DeleteAssessmentRequest
{
    AssessmentId = "some example string",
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

<code>[DeleteAssessmentRequest](src/AmazonAuditManager/Requests/Assessments/DeleteAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentError](src/AmazonAuditManager/Errors/DeleteAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAssessmentError&gt;&gt; DeleteAssessmentAsResult(DeleteAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssessmentResponse&gt; GetAssessment(GetAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specified assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessments.GetAssessment(new GetAssessmentRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetAssessmentResponse
}
catch (ApiException<GetAssessmentError> ex)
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
var result = await client.Assessments.GetAssessmentAsResult(new GetAssessmentRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAssessmentResponse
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

<code>[GetAssessmentRequest](src/AmazonAuditManager/Requests/Assessments/GetAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssessmentResponse](src/AmazonAuditManager/Models/GetAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetAssessmentError](src/AmazonAuditManager/Errors/GetAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAssessmentResponse, GetAssessmentError&gt;&gt; GetAssessmentAsResult(GetAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssessmentsResponse&gt; ListAssessments(ListAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of current and past assessments from Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessments.ListAssessments(new ListAssessmentsRequest());
    // TODO: Handle 'response' of type ListAssessmentsResponse
}
catch (ApiException<ListAssessmentsError> ex)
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
var result = await client.Assessments.ListAssessmentsAsResult(new ListAssessmentsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssessmentsResponse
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

<code>[ListAssessmentsRequest](src/AmazonAuditManager/Requests/Assessments/ListAssessmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssessmentsResponse](src/AmazonAuditManager/Models/ListAssessmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentsError](src/AmazonAuditManager/Errors/ListAssessmentsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssessmentsResponse, ListAssessmentsError&gt;&gt; ListAssessmentsAsResult(ListAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssessmentResponse&gt; UpdateAssessment(UpdateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Edits an Audit Manager assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessments.UpdateAssessment(new UpdateAssessmentRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssessmentResponse
}
catch (ApiException<UpdateAssessmentError> ex)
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
var result = await client.Assessments.UpdateAssessmentAsResult(new UpdateAssessmentRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssessmentResponse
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

<code>[UpdateAssessmentRequest](src/AmazonAuditManager/Requests/Assessments/UpdateAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssessmentResponse](src/AmazonAuditManager/Models/UpdateAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentError](src/AmazonAuditManager/Errors/UpdateAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssessmentResponse, UpdateAssessmentError&gt;&gt; UpdateAssessmentAsResult(UpdateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssessmentStatusResponse&gt; UpdateAssessmentStatus(UpdateAssessmentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of an assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assessments.UpdateAssessmentStatus(new UpdateAssessmentStatusRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssessmentStatusResponse
}
catch (ApiException<UpdateAssessmentStatusError> ex)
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
var result = await client.Assessments.UpdateAssessmentStatusAsResult(new UpdateAssessmentStatusRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssessmentStatusResponse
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

<code>[UpdateAssessmentStatusRequest](src/AmazonAuditManager/Requests/Assessments/UpdateAssessmentStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssessmentStatusResponse](src/AmazonAuditManager/Models/UpdateAssessmentStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentStatusError](src/AmazonAuditManager/Errors/UpdateAssessmentStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssessmentStatusResponse, UpdateAssessmentStatusError&gt;&gt; UpdateAssessmentStatusAsResult(UpdateAssessmentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Controls

> Source: [Controls](src/AmazonAuditManager/Api/Controls.cs)

<details>
<summary><code>Task&lt;CreateControlResponse&gt; CreateControl(CreateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new custom control in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.CreateControl(new CreateControlRequest());
    // TODO: Handle 'response' of type CreateControlResponse
}
catch (ApiException<CreateControlError> ex)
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
var result = await client.Controls.CreateControlAsResult(new CreateControlRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateControlResponse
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

<code>[CreateControlRequest](src/AmazonAuditManager/Requests/Controls/CreateControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateControlResponse](src/AmazonAuditManager/Models/CreateControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[CreateControlError](src/AmazonAuditManager/Errors/CreateControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateControlResponse, CreateControlError&gt;&gt; CreateControlAsResult(CreateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteControl(DeleteControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom control in Audit Manager. When you invoke this operation, the custom control is deleted from any frameworks or assessments that it’s currently part of. As a result, Audit Manager will stop collecting evidence for that custom control in all of your assessments. This includes assessments that you previously created before you deleted the custom control.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.DeleteControl(new DeleteControlRequest { ControlId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteControlError> ex)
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
var result = await client.Controls.DeleteControlAsResult(new DeleteControlRequest
{
    ControlId = "some example string",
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

<code>[DeleteControlRequest](src/AmazonAuditManager/Requests/Controls/DeleteControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeleteControlError](src/AmazonAuditManager/Errors/DeleteControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteControlError&gt;&gt; DeleteControlAsResult(DeleteControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetControlResponse&gt; GetControl(GetControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specified control.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.GetControl(new GetControlRequest { ControlId = "some example string" });
    // TODO: Handle 'response' of type GetControlResponse
}
catch (ApiException<GetControlError> ex)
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
var result = await client.Controls.GetControlAsResult(new GetControlRequest { ControlId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetControlResponse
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

<code>[GetControlRequest](src/AmazonAuditManager/Requests/Controls/GetControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetControlResponse](src/AmazonAuditManager/Models/GetControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetControlError](src/AmazonAuditManager/Errors/GetControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetControlResponse, GetControlError&gt;&gt; GetControlAsResult(GetControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListControlsResponse&gt; ListControls(ListControlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of controls from Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.ListControls(new ListControlsRequest { ControlType = ControlType.Standard });
    // TODO: Handle 'response' of type ListControlsResponse
}
catch (ApiException<ListControlsError> ex)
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
var result = await client.Controls.ListControlsAsResult(new ListControlsRequest { ControlType = ControlType.Standard });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListControlsResponse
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

<code>[ListControlsRequest](src/AmazonAuditManager/Requests/Controls/ListControlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListControlsResponse](src/AmazonAuditManager/Models/ListControlsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListControlsError](src/AmazonAuditManager/Errors/ListControlsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListControlsResponse, ListControlsError&gt;&gt; ListControlsAsResult(ListControlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssessmentControlResponse&gt; UpdateAssessmentControl(UpdateAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a control within an assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.UpdateAssessmentControl(new UpdateAssessmentControlRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        ControlId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssessmentControlResponse
}
catch (ApiException<UpdateAssessmentControlError> ex)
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
var result = await client.Controls.UpdateAssessmentControlAsResult(new UpdateAssessmentControlRequest
{
    AssessmentId = "some example string",
    ControlSetId = "some example string",
    ControlId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssessmentControlResponse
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

<code>[UpdateAssessmentControlRequest](src/AmazonAuditManager/Requests/Controls/UpdateAssessmentControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssessmentControlResponse](src/AmazonAuditManager/Models/UpdateAssessmentControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentControlError](src/AmazonAuditManager/Errors/UpdateAssessmentControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssessmentControlResponse, UpdateAssessmentControlError&gt;&gt; UpdateAssessmentControlAsResult(UpdateAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateControlResponse&gt; UpdateControl(UpdateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a custom control in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Controls.UpdateControl(new UpdateControlRequest { ControlId = "some example string" });
    // TODO: Handle 'response' of type UpdateControlResponse
}
catch (ApiException<UpdateControlError> ex)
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
var result = await client.Controls.UpdateControlAsResult(new UpdateControlRequest
{
    ControlId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateControlResponse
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

<code>[UpdateControlRequest](src/AmazonAuditManager/Requests/Controls/UpdateControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateControlResponse](src/AmazonAuditManager/Models/UpdateControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateControlError](src/AmazonAuditManager/Errors/UpdateControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateControlResponse, UpdateControlError&gt;&gt; UpdateControlAsResult(UpdateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Delegations

> Source: [Delegations](src/AmazonAuditManager/Api/Delegations.cs)

<details>
<summary><code>Task&lt;BatchCreateDelegationByAssessmentResponse&gt; BatchCreateDelegationByAssessment(BatchCreateDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a batch of delegations for an assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegations.BatchCreateDelegationByAssessment(
        new BatchCreateDelegationByAssessmentRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type BatchCreateDelegationByAssessmentResponse
}
catch (ApiException<BatchCreateDelegationByAssessmentApiError> ex)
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
var result = await client.Delegations.BatchCreateDelegationByAssessmentAsResult(
    new BatchCreateDelegationByAssessmentRequest { AssessmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchCreateDelegationByAssessmentResponse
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

<code>[BatchCreateDelegationByAssessmentRequest](src/AmazonAuditManager/Requests/Delegations/BatchCreateDelegationByAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchCreateDelegationByAssessmentResponse](src/AmazonAuditManager/Models/BatchCreateDelegationByAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[BatchCreateDelegationByAssessmentApiError](src/AmazonAuditManager/Errors/BatchCreateDelegationByAssessmentApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchCreateDelegationByAssessmentResponse, BatchCreateDelegationByAssessmentApiError&gt;&gt; BatchCreateDelegationByAssessmentAsResult(BatchCreateDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDeleteDelegationByAssessmentResponse&gt; BatchDeleteDelegationByAssessment(BatchDeleteDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a batch of delegations for an assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegations.BatchDeleteDelegationByAssessment(
        new BatchDeleteDelegationByAssessmentRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type BatchDeleteDelegationByAssessmentResponse
}
catch (ApiException<BatchDeleteDelegationByAssessmentApiError> ex)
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
var result = await client.Delegations.BatchDeleteDelegationByAssessmentAsResult(
    new BatchDeleteDelegationByAssessmentRequest { AssessmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDeleteDelegationByAssessmentResponse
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

<code>[BatchDeleteDelegationByAssessmentRequest](src/AmazonAuditManager/Requests/Delegations/BatchDeleteDelegationByAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDeleteDelegationByAssessmentResponse](src/AmazonAuditManager/Models/BatchDeleteDelegationByAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[BatchDeleteDelegationByAssessmentApiError](src/AmazonAuditManager/Errors/BatchDeleteDelegationByAssessmentApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDeleteDelegationByAssessmentResponse, BatchDeleteDelegationByAssessmentApiError&gt;&gt; BatchDeleteDelegationByAssessmentAsResult(BatchDeleteDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDelegationsResponse&gt; GetDelegations(GetDelegationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of delegations from an audit owner to a delegate.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Delegations.GetDelegations(new GetDelegationsRequest());
    // TODO: Handle 'response' of type GetDelegationsResponse
}
catch (ApiException<GetDelegationsError> ex)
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
var result = await client.Delegations.GetDelegationsAsResult(new GetDelegationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDelegationsResponse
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

<code>[GetDelegationsRequest](src/AmazonAuditManager/Requests/Delegations/GetDelegationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDelegationsResponse](src/AmazonAuditManager/Models/GetDelegationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetDelegationsError](src/AmazonAuditManager/Errors/GetDelegationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDelegationsResponse, GetDelegationsError&gt;&gt; GetDelegationsAsResult(GetDelegationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EvidenceApi

> Source: [EvidenceApi](src/AmazonAuditManager/Api/EvidenceApi.cs)

<details>
<summary><code>Task&lt;BatchImportEvidenceToAssessmentControlResponse&gt; BatchImportEvidenceToAssessmentControl(BatchImportEvidenceToAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more pieces of evidence to a control in an Audit Manager assessment. You can import manual evidence from any S3 bucket by specifying the S3 URI of the object. You can also upload a file from your browser, or enter plain text in response to a risk assessment question. The following restrictions apply to this action: manualEvidence can be only one of the following: evidenceFileName, s3ResourcePath, or textResponse Maximum size of an individual evidence file: 100 MB Number of daily manual evidence uploads per control: 100 Supported file formats: See Supported file types for manual evidence in the Audit Manager User Guide For more information about Audit Manager service restrictions, see Quotas and restrictions for Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvidenceApi.BatchImportEvidenceToAssessmentControl(
        new BatchImportEvidenceToAssessmentControlRequest
        {
            AssessmentId = "some example string",
            ControlSetId = "some example string",
            ControlId = "some example string",
        });
    // TODO: Handle 'response' of type BatchImportEvidenceToAssessmentControlResponse
}
catch (ApiException<BatchImportEvidenceToAssessmentControlApiError> ex)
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
var result = await client.EvidenceApi.BatchImportEvidenceToAssessmentControlAsResult(
    new BatchImportEvidenceToAssessmentControlRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        ControlId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchImportEvidenceToAssessmentControlResponse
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

<code>[BatchImportEvidenceToAssessmentControlRequest](src/AmazonAuditManager/Requests/EvidenceApi/BatchImportEvidenceToAssessmentControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchImportEvidenceToAssessmentControlResponse](src/AmazonAuditManager/Models/BatchImportEvidenceToAssessmentControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[BatchImportEvidenceToAssessmentControlApiError](src/AmazonAuditManager/Errors/BatchImportEvidenceToAssessmentControlApiError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchImportEvidenceToAssessmentControlResponse, BatchImportEvidenceToAssessmentControlApiError&gt;&gt; BatchImportEvidenceToAssessmentControlAsResult(BatchImportEvidenceToAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceResponse&gt; GetEvidence(GetEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specified evidence item.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvidenceApi.GetEvidence(new GetEvidenceRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        EvidenceFolderId = "some example string",
        EvidenceId = "some example string",
    });
    // TODO: Handle 'response' of type GetEvidenceResponse
}
catch (ApiException<GetEvidenceError> ex)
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
var result = await client.EvidenceApi.GetEvidenceAsResult(new GetEvidenceRequest
{
    AssessmentId = "some example string",
    ControlSetId = "some example string",
    EvidenceFolderId = "some example string",
    EvidenceId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceResponse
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

<code>[GetEvidenceRequest](src/AmazonAuditManager/Requests/EvidenceApi/GetEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceResponse](src/AmazonAuditManager/Models/GetEvidenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceError](src/AmazonAuditManager/Errors/GetEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceResponse, GetEvidenceError&gt;&gt; GetEvidenceAsResult(GetEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceByEvidenceFolderResponse&gt; GetEvidenceByEvidenceFolder(GetEvidenceByEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all evidence from a specified evidence folder in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvidenceApi.GetEvidenceByEvidenceFolder(new GetEvidenceByEvidenceFolderRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        EvidenceFolderId = "some example string",
    });
    // TODO: Handle 'response' of type GetEvidenceByEvidenceFolderResponse
}
catch (ApiException<GetEvidenceByEvidenceFolderError> ex)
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
var result = await client.EvidenceApi.GetEvidenceByEvidenceFolderAsResult(new GetEvidenceByEvidenceFolderRequest
{
    AssessmentId = "some example string",
    ControlSetId = "some example string",
    EvidenceFolderId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceByEvidenceFolderResponse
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

<code>[GetEvidenceByEvidenceFolderRequest](src/AmazonAuditManager/Requests/EvidenceApi/GetEvidenceByEvidenceFolderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceByEvidenceFolderResponse](src/AmazonAuditManager/Models/GetEvidenceByEvidenceFolderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceByEvidenceFolderError](src/AmazonAuditManager/Errors/GetEvidenceByEvidenceFolderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceByEvidenceFolderResponse, GetEvidenceByEvidenceFolderError&gt;&gt; GetEvidenceByEvidenceFolderAsResult(GetEvidenceByEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceFoldersByAssessmentControlResponse&gt; GetEvidenceFoldersByAssessmentControl(GetEvidenceFoldersByAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of evidence folders that are associated with a specified control in an Audit Manager assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EvidenceApi.GetEvidenceFoldersByAssessmentControl(
        new GetEvidenceFoldersByAssessmentControlRequest
        {
            AssessmentId = "some example string",
            ControlSetId = "some example string",
            ControlId = "some example string",
        });
    // TODO: Handle 'response' of type GetEvidenceFoldersByAssessmentControlResponse
}
catch (ApiException<GetEvidenceFoldersByAssessmentControlError> ex)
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
var result = await client.EvidenceApi.GetEvidenceFoldersByAssessmentControlAsResult(
    new GetEvidenceFoldersByAssessmentControlRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        ControlId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceFoldersByAssessmentControlResponse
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

<code>[GetEvidenceFoldersByAssessmentControlRequest](src/AmazonAuditManager/Requests/EvidenceApi/GetEvidenceFoldersByAssessmentControlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceFoldersByAssessmentControlResponse](src/AmazonAuditManager/Models/GetEvidenceFoldersByAssessmentControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceFoldersByAssessmentControlError](src/AmazonAuditManager/Errors/GetEvidenceFoldersByAssessmentControlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceFoldersByAssessmentControlResponse, GetEvidenceFoldersByAssessmentControlError&gt;&gt; GetEvidenceFoldersByAssessmentControlAsResult(GetEvidenceFoldersByAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Frameworks

> Source: [Frameworks](src/AmazonAuditManager/Api/Frameworks.cs)

<details>
<summary><code>Task&lt;CreateAssessmentFrameworkResponse&gt; CreateAssessmentFramework(CreateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a custom framework in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Frameworks.CreateAssessmentFramework(new CreateAssessmentFrameworkRequest());
    // TODO: Handle 'response' of type CreateAssessmentFrameworkResponse
}
catch (ApiException<CreateAssessmentFrameworkError> ex)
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
var result = await client.Frameworks.CreateAssessmentFrameworkAsResult(new CreateAssessmentFrameworkRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAssessmentFrameworkResponse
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

<code>[CreateAssessmentFrameworkRequest](src/AmazonAuditManager/Requests/Frameworks/CreateAssessmentFrameworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssessmentFrameworkResponse](src/AmazonAuditManager/Models/CreateAssessmentFrameworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[CreateAssessmentFrameworkError](src/AmazonAuditManager/Errors/CreateAssessmentFrameworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAssessmentFrameworkResponse, CreateAssessmentFrameworkError&gt;&gt; CreateAssessmentFrameworkAsResult(CreateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAssessmentFramework(DeleteAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a custom framework in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Frameworks.DeleteAssessmentFramework(new DeleteAssessmentFrameworkRequest
    {
        FrameworkId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAssessmentFrameworkError> ex)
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
var result = await client.Frameworks.DeleteAssessmentFrameworkAsResult(new DeleteAssessmentFrameworkRequest
{
    FrameworkId = "some example string",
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

<code>[DeleteAssessmentFrameworkRequest](src/AmazonAuditManager/Requests/Frameworks/DeleteAssessmentFrameworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentFrameworkError](src/AmazonAuditManager/Errors/DeleteAssessmentFrameworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAssessmentFrameworkError&gt;&gt; DeleteAssessmentFrameworkAsResult(DeleteAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssessmentFrameworkResponse&gt; GetAssessmentFramework(GetAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about a specified framework.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Frameworks.GetAssessmentFramework(new GetAssessmentFrameworkRequest
    {
        FrameworkId = "some example string",
    });
    // TODO: Handle 'response' of type GetAssessmentFrameworkResponse
}
catch (ApiException<GetAssessmentFrameworkError> ex)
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
var result = await client.Frameworks.GetAssessmentFrameworkAsResult(new GetAssessmentFrameworkRequest
{
    FrameworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAssessmentFrameworkResponse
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

<code>[GetAssessmentFrameworkRequest](src/AmazonAuditManager/Requests/Frameworks/GetAssessmentFrameworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssessmentFrameworkResponse](src/AmazonAuditManager/Models/GetAssessmentFrameworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetAssessmentFrameworkError](src/AmazonAuditManager/Errors/GetAssessmentFrameworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAssessmentFrameworkResponse, GetAssessmentFrameworkError&gt;&gt; GetAssessmentFrameworkAsResult(GetAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssessmentFrameworksResponse&gt; ListAssessmentFrameworks(ListAssessmentFrameworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the frameworks that are available in the Audit Manager framework library.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Frameworks.ListAssessmentFrameworks(new ListAssessmentFrameworksRequest
    {
        FrameworkType = FrameworkType.Standard,
    });
    // TODO: Handle 'response' of type ListAssessmentFrameworksResponse
}
catch (ApiException<ListAssessmentFrameworksError> ex)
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
var result = await client.Frameworks.ListAssessmentFrameworksAsResult(new ListAssessmentFrameworksRequest
{
    FrameworkType = FrameworkType.Standard,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssessmentFrameworksResponse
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

<code>[ListAssessmentFrameworksRequest](src/AmazonAuditManager/Requests/Frameworks/ListAssessmentFrameworksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssessmentFrameworksResponse](src/AmazonAuditManager/Models/ListAssessmentFrameworksResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentFrameworksError](src/AmazonAuditManager/Errors/ListAssessmentFrameworksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssessmentFrameworksResponse, ListAssessmentFrameworksError&gt;&gt; ListAssessmentFrameworksAsResult(ListAssessmentFrameworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssessmentFrameworkResponse&gt; UpdateAssessmentFramework(UpdateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a custom framework in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Frameworks.UpdateAssessmentFramework(new UpdateAssessmentFrameworkRequest
    {
        FrameworkId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssessmentFrameworkResponse
}
catch (ApiException<UpdateAssessmentFrameworkError> ex)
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
var result = await client.Frameworks.UpdateAssessmentFrameworkAsResult(new UpdateAssessmentFrameworkRequest
{
    FrameworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssessmentFrameworkResponse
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

<code>[UpdateAssessmentFrameworkRequest](src/AmazonAuditManager/Requests/Frameworks/UpdateAssessmentFrameworkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssessmentFrameworkResponse](src/AmazonAuditManager/Models/UpdateAssessmentFrameworkResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentFrameworkError](src/AmazonAuditManager/Errors/UpdateAssessmentFrameworkError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssessmentFrameworkResponse, UpdateAssessmentFrameworkError&gt;&gt; UpdateAssessmentFrameworkAsResult(UpdateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## InsightsApi

> Source: [InsightsApi](src/AmazonAuditManager/Api/InsightsApi.cs)

<details>
<summary><code>Task&lt;GetInsightsResponse&gt; GetInsights(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the latest analytics data for all your current active assessments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightsApi.GetInsights();
    // TODO: Handle 'response' of type GetInsightsResponse
}
catch (ApiException<GetInsightsError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.InsightsApi.GetInsightsAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInsightsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInsightsResponse](src/AmazonAuditManager/Models/GetInsightsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetInsightsError](src/AmazonAuditManager/Errors/GetInsightsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInsightsResponse, GetInsightsError&gt;&gt; GetInsightsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetInsightsByAssessmentResponse&gt; GetInsightsByAssessment(GetInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the latest analytics data for a specific active assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightsApi.GetInsightsByAssessment(new GetInsightsByAssessmentRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetInsightsByAssessmentResponse
}
catch (ApiException<GetInsightsByAssessmentError> ex)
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
var result = await client.InsightsApi.GetInsightsByAssessmentAsResult(new GetInsightsByAssessmentRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetInsightsByAssessmentResponse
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

<code>[GetInsightsByAssessmentRequest](src/AmazonAuditManager/Requests/InsightsApi/GetInsightsByAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetInsightsByAssessmentResponse](src/AmazonAuditManager/Models/GetInsightsByAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetInsightsByAssessmentError](src/AmazonAuditManager/Errors/GetInsightsByAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetInsightsByAssessmentResponse, GetInsightsByAssessmentError&gt;&gt; GetInsightsByAssessmentAsResult(GetInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssessmentControlInsightsByControlDomainResponse&gt; ListAssessmentControlInsightsByControlDomain(ListAssessmentControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the latest analytics data for controls within a specific control domain and a specific active assessment. Control insights are listed only if the control belongs to the control domain and assessment that was specified. Moreover, the control must have collected evidence on the lastUpdated date of controlInsightsByAssessment. If neither of these conditions are met, no data is listed for that control.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightsApi.ListAssessmentControlInsightsByControlDomain(
        new ListAssessmentControlInsightsByControlDomainRequest
        {
            ControlDomainId = "some example string",
            AssessmentId = "some example string",
        });
    // TODO: Handle 'response' of type ListAssessmentControlInsightsByControlDomainResponse
}
catch (ApiException<ListAssessmentControlInsightsByControlDomainError> ex)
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
var result = await client.InsightsApi.ListAssessmentControlInsightsByControlDomainAsResult(
    new ListAssessmentControlInsightsByControlDomainRequest
    {
        ControlDomainId = "some example string",
        AssessmentId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssessmentControlInsightsByControlDomainResponse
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

<code>[ListAssessmentControlInsightsByControlDomainRequest](src/AmazonAuditManager/Requests/InsightsApi/ListAssessmentControlInsightsByControlDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssessmentControlInsightsByControlDomainResponse](src/AmazonAuditManager/Models/ListAssessmentControlInsightsByControlDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentControlInsightsByControlDomainError](src/AmazonAuditManager/Errors/ListAssessmentControlInsightsByControlDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssessmentControlInsightsByControlDomainResponse, ListAssessmentControlInsightsByControlDomainError&gt;&gt; ListAssessmentControlInsightsByControlDomainAsResult(ListAssessmentControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListControlDomainInsightsResponse&gt; ListControlDomainInsights(ListControlDomainInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the latest analytics data for control domains across all of your active assessments. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference. A control domain is listed only if at least one of the controls within that domain collected evidence on the lastUpdated date of controlDomainInsights. If this condition isn’t met, no data is listed for that control domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightsApi.ListControlDomainInsights(new ListControlDomainInsightsRequest());
    // TODO: Handle 'response' of type ListControlDomainInsightsResponse
}
catch (ApiException<ListControlDomainInsightsError> ex)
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
var result = await client.InsightsApi.ListControlDomainInsightsAsResult(new ListControlDomainInsightsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListControlDomainInsightsResponse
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

<code>[ListControlDomainInsightsRequest](src/AmazonAuditManager/Requests/InsightsApi/ListControlDomainInsightsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListControlDomainInsightsResponse](src/AmazonAuditManager/Models/ListControlDomainInsightsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListControlDomainInsightsError](src/AmazonAuditManager/Errors/ListControlDomainInsightsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListControlDomainInsightsResponse, ListControlDomainInsightsError&gt;&gt; ListControlDomainInsightsAsResult(ListControlDomainInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListControlDomainInsightsByAssessmentResponse&gt; ListControlDomainInsightsByAssessment(ListControlDomainInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists analytics data for control domains within a specified active assessment. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference. A control domain is listed only if at least one of the controls within that domain collected evidence on the lastUpdated date of controlDomainInsights. If this condition isn’t met, no data is listed for that domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightsApi.ListControlDomainInsightsByAssessment(
        new ListControlDomainInsightsByAssessmentRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type ListControlDomainInsightsByAssessmentResponse
}
catch (ApiException<ListControlDomainInsightsByAssessmentError> ex)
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
var result = await client.InsightsApi.ListControlDomainInsightsByAssessmentAsResult(
    new ListControlDomainInsightsByAssessmentRequest { AssessmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListControlDomainInsightsByAssessmentResponse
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

<code>[ListControlDomainInsightsByAssessmentRequest](src/AmazonAuditManager/Requests/InsightsApi/ListControlDomainInsightsByAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListControlDomainInsightsByAssessmentResponse](src/AmazonAuditManager/Models/ListControlDomainInsightsByAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListControlDomainInsightsByAssessmentError](src/AmazonAuditManager/Errors/ListControlDomainInsightsByAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListControlDomainInsightsByAssessmentResponse, ListControlDomainInsightsByAssessmentError&gt;&gt; ListControlDomainInsightsByAssessmentAsResult(ListControlDomainInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListControlInsightsByControlDomainResponse&gt; ListControlInsightsByControlDomain(ListControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the latest analytics data for controls within a specific control domain across all active assessments. Control insights are listed only if the control belongs to the control domain that was specified and the control collected evidence on the lastUpdated date of controlInsightsMetadata. If neither of these conditions are met, no data is listed for that control.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.InsightsApi.ListControlInsightsByControlDomain(
        new ListControlInsightsByControlDomainRequest { ControlDomainId = "some example string" });
    // TODO: Handle 'response' of type ListControlInsightsByControlDomainResponse
}
catch (ApiException<ListControlInsightsByControlDomainError> ex)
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
var result = await client.InsightsApi.ListControlInsightsByControlDomainAsResult(
    new ListControlInsightsByControlDomainRequest { ControlDomainId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListControlInsightsByControlDomainResponse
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

<code>[ListControlInsightsByControlDomainRequest](src/AmazonAuditManager/Requests/InsightsApi/ListControlInsightsByControlDomainRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListControlInsightsByControlDomainResponse](src/AmazonAuditManager/Models/ListControlInsightsByControlDomainResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListControlInsightsByControlDomainError](src/AmazonAuditManager/Errors/ListControlInsightsByControlDomainError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListControlInsightsByControlDomainResponse, ListControlInsightsByControlDomainError&gt;&gt; ListControlInsightsByControlDomainAsResult(ListControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonAuditManager/Api/Operations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AssociateAssessmentReportEvidenceFolder(AssociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates an evidence folder to an assessment report in an Audit Manager assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AssociateAssessmentReportEvidenceFolder(
        new AssociateAssessmentReportEvidenceFolderRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AssociateAssessmentReportEvidenceFolderError> ex)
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
var result = await client.Operations.AssociateAssessmentReportEvidenceFolderAsResult(
    new AssociateAssessmentReportEvidenceFolderRequest { AssessmentId = "some example string" });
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

<code>[AssociateAssessmentReportEvidenceFolderRequest](src/AmazonAuditManager/Requests/Operations/AssociateAssessmentReportEvidenceFolderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[AssociateAssessmentReportEvidenceFolderError](src/AmazonAuditManager/Errors/AssociateAssessmentReportEvidenceFolderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, AssociateAssessmentReportEvidenceFolderError&gt;&gt; AssociateAssessmentReportEvidenceFolderAsResult(AssociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchAssociateAssessmentReportEvidenceResponse&gt; BatchAssociateAssessmentReportEvidence(BatchAssociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a list of evidence to an assessment report in an Audit Manager assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchAssociateAssessmentReportEvidence(
        new BatchAssociateAssessmentReportEvidenceRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type BatchAssociateAssessmentReportEvidenceResponse
}
catch (ApiException<BatchAssociateAssessmentReportEvidenceError> ex)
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
var result = await client.Operations.BatchAssociateAssessmentReportEvidenceAsResult(
    new BatchAssociateAssessmentReportEvidenceRequest { AssessmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchAssociateAssessmentReportEvidenceResponse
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

<code>[BatchAssociateAssessmentReportEvidenceRequest](src/AmazonAuditManager/Requests/Operations/BatchAssociateAssessmentReportEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchAssociateAssessmentReportEvidenceResponse](src/AmazonAuditManager/Models/BatchAssociateAssessmentReportEvidenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[BatchAssociateAssessmentReportEvidenceError](src/AmazonAuditManager/Errors/BatchAssociateAssessmentReportEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchAssociateAssessmentReportEvidenceResponse, BatchAssociateAssessmentReportEvidenceError&gt;&gt; BatchAssociateAssessmentReportEvidenceAsResult(BatchAssociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BatchDisassociateAssessmentReportEvidenceResponse&gt; BatchDisassociateAssessmentReportEvidence(BatchDisassociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates a list of evidence from an assessment report in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BatchDisassociateAssessmentReportEvidence(
        new BatchDisassociateAssessmentReportEvidenceRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type BatchDisassociateAssessmentReportEvidenceResponse
}
catch (ApiException<BatchDisassociateAssessmentReportEvidenceError> ex)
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
var result = await client.Operations.BatchDisassociateAssessmentReportEvidenceAsResult(
    new BatchDisassociateAssessmentReportEvidenceRequest { AssessmentId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type BatchDisassociateAssessmentReportEvidenceResponse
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

<code>[BatchDisassociateAssessmentReportEvidenceRequest](src/AmazonAuditManager/Requests/Operations/BatchDisassociateAssessmentReportEvidenceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BatchDisassociateAssessmentReportEvidenceResponse](src/AmazonAuditManager/Models/BatchDisassociateAssessmentReportEvidenceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[BatchDisassociateAssessmentReportEvidenceError](src/AmazonAuditManager/Errors/BatchDisassociateAssessmentReportEvidenceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;BatchDisassociateAssessmentReportEvidenceResponse, BatchDisassociateAssessmentReportEvidenceError&gt;&gt; BatchDisassociateAssessmentReportEvidenceAsResult(BatchDisassociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DisassociateAssessmentReportEvidenceFolder(DisassociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disassociates an evidence folder from the specified assessment report in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DisassociateAssessmentReportEvidenceFolder(
        new DisassociateAssessmentReportEvidenceFolderRequest { AssessmentId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DisassociateAssessmentReportEvidenceFolderError> ex)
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
var result = await client.Operations.DisassociateAssessmentReportEvidenceFolderAsResult(
    new DisassociateAssessmentReportEvidenceFolderRequest { AssessmentId = "some example string" });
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

<code>[DisassociateAssessmentReportEvidenceFolderRequest](src/AmazonAuditManager/Requests/Operations/DisassociateAssessmentReportEvidenceFolderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DisassociateAssessmentReportEvidenceFolderError](src/AmazonAuditManager/Errors/DisassociateAssessmentReportEvidenceFolderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DisassociateAssessmentReportEvidenceFolderError&gt;&gt; DisassociateAssessmentReportEvidenceFolderAsResult(DisassociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssessmentReportUrlResponse&gt; GetAssessmentReportUrl(GetAssessmentReportUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the URL of an assessment report in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetAssessmentReportUrl(new GetAssessmentReportUrlRequest
    {
        AssessmentReportId = "some example string",
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetAssessmentReportUrlResponse
}
catch (ApiException<GetAssessmentReportUrlError> ex)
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
var result = await client.Operations.GetAssessmentReportUrlAsResult(new GetAssessmentReportUrlRequest
{
    AssessmentReportId = "some example string",
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAssessmentReportUrlResponse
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

<code>[GetAssessmentReportUrlRequest](src/AmazonAuditManager/Requests/Operations/GetAssessmentReportUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssessmentReportUrlResponse](src/AmazonAuditManager/Models/GetAssessmentReportUrlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetAssessmentReportUrlError](src/AmazonAuditManager/Errors/GetAssessmentReportUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAssessmentReportUrlResponse, GetAssessmentReportUrlError&gt;&gt; GetAssessmentReportUrlAsResult(GetAssessmentReportUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetChangeLogsResponse&gt; GetChangeLogs(GetChangeLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of changelogs from Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetChangeLogs(new GetChangeLogsRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetChangeLogsResponse
}
catch (ApiException<GetChangeLogsError> ex)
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
var result = await client.Operations.GetChangeLogsAsResult(new GetChangeLogsRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetChangeLogsResponse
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

<code>[GetChangeLogsRequest](src/AmazonAuditManager/Requests/Operations/GetChangeLogsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetChangeLogsResponse](src/AmazonAuditManager/Models/GetChangeLogsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetChangeLogsError](src/AmazonAuditManager/Errors/GetChangeLogsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetChangeLogsResponse, GetChangeLogsError&gt;&gt; GetChangeLogsAsResult(GetChangeLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceFileUploadUrlResponse&gt; GetEvidenceFileUploadUrl(GetEvidenceFileUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a presigned Amazon S3 URL that can be used to upload a file as manual evidence. For instructions on how to use this operation, see Upload a file from your browser in the Audit Manager User Guide. The following restrictions apply to this operation: Maximum size of an individual evidence file: 100 MB Number of daily manual evidence uploads per control: 100 Supported file formats: See Supported file types for manual evidence in the Audit Manager User Guide For more information about Audit Manager service restrictions, see Quotas and restrictions for Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEvidenceFileUploadUrl(new GetEvidenceFileUploadUrlRequest
    {
        FileName = "some example string",
    });
    // TODO: Handle 'response' of type GetEvidenceFileUploadUrlResponse
}
catch (ApiException<GetEvidenceFileUploadUrlError> ex)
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
var result = await client.Operations.GetEvidenceFileUploadUrlAsResult(new GetEvidenceFileUploadUrlRequest
{
    FileName = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceFileUploadUrlResponse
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

<code>[GetEvidenceFileUploadUrlRequest](src/AmazonAuditManager/Requests/Operations/GetEvidenceFileUploadUrlRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceFileUploadUrlResponse](src/AmazonAuditManager/Models/GetEvidenceFileUploadUrlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceFileUploadUrlError](src/AmazonAuditManager/Errors/GetEvidenceFileUploadUrlError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceFileUploadUrlResponse, GetEvidenceFileUploadUrlError&gt;&gt; GetEvidenceFileUploadUrlAsResult(GetEvidenceFileUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceFolderResponse&gt; GetEvidenceFolder(GetEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an evidence folder from a specified assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEvidenceFolder(new GetEvidenceFolderRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        EvidenceFolderId = "some example string",
    });
    // TODO: Handle 'response' of type GetEvidenceFolderResponse
}
catch (ApiException<GetEvidenceFolderError> ex)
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
var result = await client.Operations.GetEvidenceFolderAsResult(new GetEvidenceFolderRequest
{
    AssessmentId = "some example string",
    ControlSetId = "some example string",
    EvidenceFolderId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceFolderResponse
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

<code>[GetEvidenceFolderRequest](src/AmazonAuditManager/Requests/Operations/GetEvidenceFolderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceFolderResponse](src/AmazonAuditManager/Models/GetEvidenceFolderResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceFolderError](src/AmazonAuditManager/Errors/GetEvidenceFolderError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceFolderResponse, GetEvidenceFolderError&gt;&gt; GetEvidenceFolderAsResult(GetEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceFoldersByAssessmentResponse&gt; GetEvidenceFoldersByAssessment(GetEvidenceFoldersByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the evidence folders from a specified assessment in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEvidenceFoldersByAssessment(new GetEvidenceFoldersByAssessmentRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type GetEvidenceFoldersByAssessmentResponse
}
catch (ApiException<GetEvidenceFoldersByAssessmentError> ex)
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
var result = await client.Operations.GetEvidenceFoldersByAssessmentAsResult(new GetEvidenceFoldersByAssessmentRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceFoldersByAssessmentResponse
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

<code>[GetEvidenceFoldersByAssessmentRequest](src/AmazonAuditManager/Requests/Operations/GetEvidenceFoldersByAssessmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceFoldersByAssessmentResponse](src/AmazonAuditManager/Models/GetEvidenceFoldersByAssessmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceFoldersByAssessmentError](src/AmazonAuditManager/Errors/GetEvidenceFoldersByAssessmentError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceFoldersByAssessmentResponse, GetEvidenceFoldersByAssessmentError&gt;&gt; GetEvidenceFoldersByAssessmentAsResult(GetEvidenceFoldersByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEvidenceFoldersByAssessmentControlResponse&gt; GetEvidenceFoldersByAssessmentControl2(GetEvidenceFoldersByAssessmentControl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of evidence folders that are associated with a specified control in an Audit Manager assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetEvidenceFoldersByAssessmentControl2(
        new GetEvidenceFoldersByAssessmentControl2Request
        {
            AssessmentId = "some example string",
            ControlSetId = "some example string",
            ControlId = "some example string",
        });
    // TODO: Handle 'response' of type GetEvidenceFoldersByAssessmentControlResponse
}
catch (ApiException<GetEvidenceFoldersByAssessmentControl2Error> ex)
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
var result = await client.Operations.GetEvidenceFoldersByAssessmentControl2AsResult(
    new GetEvidenceFoldersByAssessmentControl2Request
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
        ControlId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEvidenceFoldersByAssessmentControlResponse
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

<code>[GetEvidenceFoldersByAssessmentControl2Request](src/AmazonAuditManager/Requests/Operations/GetEvidenceFoldersByAssessmentControl2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEvidenceFoldersByAssessmentControlResponse](src/AmazonAuditManager/Models/GetEvidenceFoldersByAssessmentControlResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetEvidenceFoldersByAssessmentControl2Error](src/AmazonAuditManager/Errors/GetEvidenceFoldersByAssessmentControl2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEvidenceFoldersByAssessmentControlResponse, GetEvidenceFoldersByAssessmentControl2Error&gt;&gt; GetEvidenceFoldersByAssessmentControl2AsResult(GetEvidenceFoldersByAssessmentControl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetServicesInScopeResponse&gt; GetServicesInScope(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of the Amazon Web Services services from which Audit Manager can collect evidence. Audit Manager defines which Amazon Web Services services are in scope for an assessment. Audit Manager infers this scope by examining the assessment’s controls and their data sources, and then mapping this information to one or more of the corresponding Amazon Web Services services that are in this list. For information about why it's no longer possible to specify services in scope manually, see I can't edit the services in scope for my assessment in the Troubleshooting section of the Audit Manager user guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetServicesInScope();
    // TODO: Handle 'response' of type GetServicesInScopeResponse
}
catch (ApiException<GetServicesInScopeError> ex)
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
var result = await client.Operations.GetServicesInScopeAsResult();
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetServicesInScopeResponse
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

**OnSuccess**: <code>[GetServicesInScopeResponse](src/AmazonAuditManager/Models/GetServicesInScopeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetServicesInScopeError](src/AmazonAuditManager/Errors/GetServicesInScopeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetServicesInScopeResponse, GetServicesInScopeError&gt;&gt; GetServicesInScopeAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListKeywordsForDataSourceResponse&gt; ListKeywordsForDataSource(ListKeywordsForDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of keywords that are pre-mapped to the specified control data source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListKeywordsForDataSource(new ListKeywordsForDataSourceRequest
    {
        Source = Source.AwsCloudtrail,
    });
    // TODO: Handle 'response' of type ListKeywordsForDataSourceResponse
}
catch (ApiException<ListKeywordsForDataSourceError> ex)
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
var result = await client.Operations.ListKeywordsForDataSourceAsResult(new ListKeywordsForDataSourceRequest
{
    Source = Source.AwsCloudtrail,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListKeywordsForDataSourceResponse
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

<code>[ListKeywordsForDataSourceRequest](src/AmazonAuditManager/Requests/Operations/ListKeywordsForDataSourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListKeywordsForDataSourceResponse](src/AmazonAuditManager/Models/ListKeywordsForDataSourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListKeywordsForDataSourceError](src/AmazonAuditManager/Errors/ListKeywordsForDataSourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListKeywordsForDataSourceResponse, ListKeywordsForDataSourceError&gt;&gt; ListKeywordsForDataSourceAsResult(ListKeywordsForDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListNotificationsResponse&gt; ListNotifications(ListNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all Audit Manager notifications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListNotifications(new ListNotificationsRequest());
    // TODO: Handle 'response' of type ListNotificationsResponse
}
catch (ApiException<ListNotificationsError> ex)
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
var result = await client.Operations.ListNotificationsAsResult(new ListNotificationsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListNotificationsResponse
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

<code>[ListNotificationsRequest](src/AmazonAuditManager/Requests/Operations/ListNotificationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListNotificationsResponse](src/AmazonAuditManager/Models/ListNotificationsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListNotificationsError](src/AmazonAuditManager/Errors/ListNotificationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListNotificationsResponse, ListNotificationsError&gt;&gt; ListNotificationsAsResult(ListNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartAssessmentFrameworkShareResponse&gt; StartAssessmentFrameworkShare(StartAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a share request for a custom framework in Audit Manager. The share request specifies a recipient and notifies them that a custom framework is available. Recipients have 120 days to accept or decline the request. If no action is taken, the share request expires. When you create a share request, Audit Manager stores a snapshot of your custom framework in the US East (N. Virginia) Amazon Web Services Region. Audit Manager also stores a backup of the same snapshot in the US West (Oregon) Amazon Web Services Region. Audit Manager deletes the snapshot and the backup snapshot when one of the following events occurs: The sender revokes the share request. The recipient declines the share request. The recipient encounters an error and doesn't successfully accept the share request. The share request expires before the recipient responds to the request. When a sender resends a share request, the snapshot is replaced with an updated version that corresponds with the latest version of the custom framework. When a recipient accepts a share request, the snapshot is replicated into their Amazon Web Services account under the Amazon Web Services Region that was specified in the share request

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.StartAssessmentFrameworkShare(new StartAssessmentFrameworkShareRequest
    {
        FrameworkId = "some example string",
    });
    // TODO: Handle 'response' of type StartAssessmentFrameworkShareResponse
}
catch (ApiException<StartAssessmentFrameworkShareError> ex)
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
var result = await client.Operations.StartAssessmentFrameworkShareAsResult(new StartAssessmentFrameworkShareRequest
{
    FrameworkId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartAssessmentFrameworkShareResponse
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

<code>[StartAssessmentFrameworkShareRequest](src/AmazonAuditManager/Requests/Operations/StartAssessmentFrameworkShareRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartAssessmentFrameworkShareResponse](src/AmazonAuditManager/Models/StartAssessmentFrameworkShareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[StartAssessmentFrameworkShareError](src/AmazonAuditManager/Errors/StartAssessmentFrameworkShareError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartAssessmentFrameworkShareResponse, StartAssessmentFrameworkShareError&gt;&gt; StartAssessmentFrameworkShareAsResult(StartAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssessmentControlSetStatusResponse&gt; UpdateAssessmentControlSetStatus(UpdateAssessmentControlSetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a control set in an Audit Manager assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UpdateAssessmentControlSetStatus(new UpdateAssessmentControlSetStatusRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssessmentControlSetStatusResponse
}
catch (ApiException<UpdateAssessmentControlSetStatusError> ex)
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
var result = await client.Operations.UpdateAssessmentControlSetStatusAsResult(
    new UpdateAssessmentControlSetStatusRequest
    {
        AssessmentId = "some example string",
        ControlSetId = "some example string",
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssessmentControlSetStatusResponse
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

<code>[UpdateAssessmentControlSetStatusRequest](src/AmazonAuditManager/Requests/Operations/UpdateAssessmentControlSetStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssessmentControlSetStatusResponse](src/AmazonAuditManager/Models/UpdateAssessmentControlSetStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateAssessmentControlSetStatusError](src/AmazonAuditManager/Errors/UpdateAssessmentControlSetStatusError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssessmentControlSetStatusResponse, UpdateAssessmentControlSetStatusError&gt;&gt; UpdateAssessmentControlSetStatusAsResult(UpdateAssessmentControlSetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ValidateAssessmentReportIntegrityResponse&gt; ValidateAssessmentReportIntegrity(ValidateAssessmentReportIntegrityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Validates the integrity of an assessment report in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ValidateAssessmentReportIntegrity(
        new ValidateAssessmentReportIntegrityRequest());
    // TODO: Handle 'response' of type ValidateAssessmentReportIntegrityResponse
}
catch (ApiException<ValidateAssessmentReportIntegrityError> ex)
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
var result = await client.Operations.ValidateAssessmentReportIntegrityAsResult(
    new ValidateAssessmentReportIntegrityRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ValidateAssessmentReportIntegrityResponse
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

<code>[ValidateAssessmentReportIntegrityRequest](src/AmazonAuditManager/Requests/Operations/ValidateAssessmentReportIntegrityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ValidateAssessmentReportIntegrityResponse](src/AmazonAuditManager/Models/ValidateAssessmentReportIntegrityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ValidateAssessmentReportIntegrityError](src/AmazonAuditManager/Errors/ValidateAssessmentReportIntegrityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ValidateAssessmentReportIntegrityResponse, ValidateAssessmentReportIntegrityError&gt;&gt; ValidateAssessmentReportIntegrityAsResult(ValidateAssessmentReportIntegrityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Reports

> Source: [Reports](src/AmazonAuditManager/Api/Reports.cs)

<details>
<summary><code>Task&lt;CreateAssessmentReportResponse&gt; CreateAssessmentReport(CreateAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an assessment report for the specified assessment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.CreateAssessmentReport(new CreateAssessmentReportRequest
    {
        AssessmentId = "some example string",
    });
    // TODO: Handle 'response' of type CreateAssessmentReportResponse
}
catch (ApiException<CreateAssessmentReportError> ex)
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
var result = await client.Reports.CreateAssessmentReportAsResult(new CreateAssessmentReportRequest
{
    AssessmentId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateAssessmentReportResponse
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

<code>[CreateAssessmentReportRequest](src/AmazonAuditManager/Requests/Reports/CreateAssessmentReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateAssessmentReportResponse](src/AmazonAuditManager/Models/CreateAssessmentReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[CreateAssessmentReportError](src/AmazonAuditManager/Errors/CreateAssessmentReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateAssessmentReportResponse, CreateAssessmentReportError&gt;&gt; CreateAssessmentReportAsResult(CreateAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAssessmentReport(DeleteAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an assessment report in Audit Manager. When you run the DeleteAssessmentReport operation, Audit Manager attempts to delete the following data: The specified assessment report that’s stored in your S3 bucket The associated metadata that’s stored in Audit Manager If Audit Manager can’t access the assessment report in your S3 bucket, the report isn’t deleted. In this event, the DeleteAssessmentReport operation doesn’t fail. Instead, it proceeds to delete the associated metadata only. You must then delete the assessment report from the S3 bucket yourself. This scenario happens when Audit Manager receives a 403 (Forbidden) or 404 (Not Found) error from Amazon S3. To avoid this, make sure that your S3 bucket is available, and that you configured the correct permissions for Audit Manager to delete resources in your S3 bucket. For an example permissions policy that you can use, see Assessment report destination permissions in the Audit Manager User Guide. For information about the issues that could cause a 403 (Forbidden) or 404 (Not Found) error from Amazon S3, see List of Error Codes in the Amazon Simple Storage Service API Reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.DeleteAssessmentReport(new DeleteAssessmentReportRequest
    {
        AssessmentId = "some example string",
        AssessmentReportId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAssessmentReportError> ex)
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
var result = await client.Reports.DeleteAssessmentReportAsResult(new DeleteAssessmentReportRequest
{
    AssessmentId = "some example string",
    AssessmentReportId = "some example string",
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

<code>[DeleteAssessmentReportRequest](src/AmazonAuditManager/Requests/Reports/DeleteAssessmentReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[DeleteAssessmentReportError](src/AmazonAuditManager/Errors/DeleteAssessmentReportError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteAssessmentReportError&gt;&gt; DeleteAssessmentReportAsResult(DeleteAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListAssessmentReportsResponse&gt; ListAssessmentReports(ListAssessmentReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of assessment reports created in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Reports.ListAssessmentReports(new ListAssessmentReportsRequest());
    // TODO: Handle 'response' of type ListAssessmentReportsResponse
}
catch (ApiException<ListAssessmentReportsError> ex)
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
var result = await client.Reports.ListAssessmentReportsAsResult(new ListAssessmentReportsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListAssessmentReportsResponse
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

<code>[ListAssessmentReportsRequest](src/AmazonAuditManager/Requests/Reports/ListAssessmentReportsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListAssessmentReportsResponse](src/AmazonAuditManager/Models/ListAssessmentReportsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListAssessmentReportsError](src/AmazonAuditManager/Errors/ListAssessmentReportsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListAssessmentReportsResponse, ListAssessmentReportsError&gt;&gt; ListAssessmentReportsAsResult(ListAssessmentReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SettingsApi

> Source: [SettingsApi](src/AmazonAuditManager/Api/SettingsApi.cs)

<details>
<summary><code>Task&lt;GetSettingsResponse&gt; GetSettings(GetSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the settings for a specified Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SettingsApi.GetSettings(new GetSettingsRequest { Attribute = AttributeEnum.All });
    // TODO: Handle 'response' of type GetSettingsResponse
}
catch (ApiException<GetSettingsError> ex)
{
    if (ex.Error.TryGetAccessDeniedException(out var error))
    {
        // TODO: Handle 'error' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SettingsApi.GetSettingsAsResult(new GetSettingsRequest { Attribute = AttributeEnum.All });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetSettingsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetAccessDeniedException(out var payload))
    {
        // TODO: Handle 'payload' of type AccessDeniedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSettingsRequest](src/AmazonAuditManager/Requests/SettingsApi/GetSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetSettingsResponse](src/AmazonAuditManager/Models/GetSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[GetSettingsError](src/AmazonAuditManager/Errors/GetSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetSettingsResponse, GetSettingsError&gt;&gt; GetSettingsAsResult(GetSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateSettingsResponse&gt; UpdateSettings(UpdateSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates Audit Manager settings for the current account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SettingsApi.UpdateSettings(new UpdateSettingsRequest());
    // TODO: Handle 'response' of type UpdateSettingsResponse
}
catch (ApiException<UpdateSettingsError> ex)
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
var result = await client.SettingsApi.UpdateSettingsAsResult(new UpdateSettingsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateSettingsResponse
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

<code>[UpdateSettingsRequest](src/AmazonAuditManager/Requests/SettingsApi/UpdateSettingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateSettingsResponse](src/AmazonAuditManager/Models/UpdateSettingsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UpdateSettingsError](src/AmazonAuditManager/Errors/UpdateSettingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateSettingsResponse, UpdateSettingsError&gt;&gt; UpdateSettingsAsResult(UpdateSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonAuditManager/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of tags for the specified resource in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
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
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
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

<code>[ListTagsForResourceRequest](src/AmazonAuditManager/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonAuditManager/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonAuditManager/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tags the specified resource in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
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
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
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

<code>[TagResourceRequest](src/AmazonAuditManager/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonAuditManager/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from a resource in Audit Manager.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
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
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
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

<code>[UntagResourceRequest](src/AmazonAuditManager/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAuditManager/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonAuditManager/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

