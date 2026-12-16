<!-- Generated file — do not edit; regenerated with the SDK. -->

# Frameworks — operations

Accessor: `client.Frameworks` · Source: `src/AmazonAuditManager/Api/Frameworks.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssessmentFramework

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssessmentFramework(CreateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAssessmentFrameworkResponse`
- **Result**: `Task<ApiResult<CreateAssessmentFrameworkResponse, CreateAssessmentFrameworkError>> CreateAssessmentFrameworkAsResult(CreateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssessmentFrameworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssessmentFrameworkRequest` | `src/AmazonAuditManager/Requests/Frameworks/CreateAssessmentFrameworkRequest.cs` |
| `AssessmentFrameworksRequest` | `src/AmazonAuditManager/Models/AssessmentFrameworksRequest.cs` |
| `CreateAssessmentFrameworkResponse` | `src/AmazonAuditManager/Models/CreateAssessmentFrameworkResponse.cs` |
| `CreateAssessmentFrameworkError` | `src/AmazonAuditManager/Errors/CreateAssessmentFrameworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### DeleteAssessmentFramework

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessmentFramework(DeleteAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FrameworkId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentFrameworkError>> DeleteAssessmentFrameworkAsResult(DeleteAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentFrameworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentFrameworkRequest` | `src/AmazonAuditManager/Requests/Frameworks/DeleteAssessmentFrameworkRequest.cs` |
| `DeleteAssessmentFrameworkError` | `src/AmazonAuditManager/Errors/DeleteAssessmentFrameworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetAssessmentFramework

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssessmentFramework(GetAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FrameworkId`
- **Returns**: `GetAssessmentFrameworkResponse`
- **Result**: `Task<ApiResult<GetAssessmentFrameworkResponse, GetAssessmentFrameworkError>> GetAssessmentFrameworkAsResult(GetAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssessmentFrameworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssessmentFrameworkRequest` | `src/AmazonAuditManager/Requests/Frameworks/GetAssessmentFrameworkRequest.cs` |
| `GetAssessmentFrameworkResponse` | `src/AmazonAuditManager/Models/GetAssessmentFrameworkResponse.cs` |
| `GetAssessmentFrameworkError` | `src/AmazonAuditManager/Errors/GetAssessmentFrameworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListAssessmentFrameworks

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentFrameworks(ListAssessmentFrameworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FrameworkType`
- **Query params (wire ← C#)**: `frameworkType` ← `FrameworkType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssessmentFrameworksResponse`
- **Result**: `Task<ApiResult<ListAssessmentFrameworksResponse, ListAssessmentFrameworksError>> ListAssessmentFrameworksAsResult(ListAssessmentFrameworksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentFrameworksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentFrameworksRequest` | `src/AmazonAuditManager/Requests/Frameworks/ListAssessmentFrameworksRequest.cs` |
| `FrameworkType` | `src/AmazonAuditManager/Models/Enums/FrameworkType.cs` |
| `ListAssessmentFrameworksResponse` | `src/AmazonAuditManager/Models/ListAssessmentFrameworksResponse.cs` |
| `ListAssessmentFrameworksError` | `src/AmazonAuditManager/Errors/ListAssessmentFrameworksError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateAssessmentFramework

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessmentFramework(UpdateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FrameworkId`
- **Returns**: `UpdateAssessmentFrameworkResponse`
- **Result**: `Task<ApiResult<UpdateAssessmentFrameworkResponse, UpdateAssessmentFrameworkError>> UpdateAssessmentFrameworkAsResult(UpdateAssessmentFrameworkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentFrameworkError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentFrameworkRequest` | `src/AmazonAuditManager/Requests/Frameworks/UpdateAssessmentFrameworkRequest.cs` |
| `AssessmentFrameworksRequestUpdateAssessmentFramework` | `src/AmazonAuditManager/Models/AssessmentFrameworksRequestUpdateAssessmentFramework.cs` |
| `UpdateAssessmentFrameworkResponse` | `src/AmazonAuditManager/Models/UpdateAssessmentFrameworkResponse.cs` |
| `UpdateAssessmentFrameworkError` | `src/AmazonAuditManager/Errors/UpdateAssessmentFrameworkError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

