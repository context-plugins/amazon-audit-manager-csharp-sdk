<!-- Generated file — do not edit; regenerated with the SDK. -->

# Assessmentframeworksharerequests — operations

Accessor: `client.Assessmentframeworksharerequests` · Source: `src/AmazonAuditManager/Api/Assessmentframeworksharerequests.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAssessmentFrameworkShare

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessmentFrameworkShare(DeleteAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestId`, `RequestType`
- **Query params (wire ← C#)**: `requestType` ← `RequestType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentFrameworkShareError>> DeleteAssessmentFrameworkShareAsResult(DeleteAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentFrameworkShareError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentFrameworkShareRequest` | `src/AmazonAuditManager/Requests/Assessmentframeworksharerequests/DeleteAssessmentFrameworkShareRequest.cs` |
| `RequestType` | `src/AmazonAuditManager/Models/Enums/RequestType.cs` |
| `DeleteAssessmentFrameworkShareError` | `src/AmazonAuditManager/Errors/DeleteAssessmentFrameworkShareError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListAssessmentFrameworkShareRequests

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentFrameworkShareRequests(ListAssessmentFrameworkShareRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestType`
- **Query params (wire ← C#)**: `requestType` ← `RequestType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssessmentFrameworkShareRequestsResponse`
- **Result**: `Task<ApiResult<ListAssessmentFrameworkShareRequestsResponse, ListAssessmentFrameworkShareRequestsError>> ListAssessmentFrameworkShareRequestsAsResult(ListAssessmentFrameworkShareRequestsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentFrameworkShareRequestsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentFrameworkShareRequestsRequest` | `src/AmazonAuditManager/Requests/Assessmentframeworksharerequests/ListAssessmentFrameworkShareRequestsRequest.cs` |
| `RequestType` | `src/AmazonAuditManager/Models/Enums/RequestType.cs` |
| `ListAssessmentFrameworkShareRequestsResponse` | `src/AmazonAuditManager/Models/ListAssessmentFrameworkShareRequestsResponse.cs` |
| `ListAssessmentFrameworkShareRequestsError` | `src/AmazonAuditManager/Errors/ListAssessmentFrameworkShareRequestsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateAssessmentFrameworkShare

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessmentFrameworkShare(UpdateAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RequestId`
- **Returns**: `UpdateAssessmentFrameworkShareResponse`
- **Result**: `Task<ApiResult<UpdateAssessmentFrameworkShareResponse, UpdateAssessmentFrameworkShareError>> UpdateAssessmentFrameworkShareAsResult(UpdateAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentFrameworkShareError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentFrameworkShareRequest` | `src/AmazonAuditManager/Requests/Assessmentframeworksharerequests/UpdateAssessmentFrameworkShareRequest.cs` |
| `AssessmentFrameworkShareRequestsRequest` | `src/AmazonAuditManager/Models/AssessmentFrameworkShareRequestsRequest.cs` |
| `UpdateAssessmentFrameworkShareResponse` | `src/AmazonAuditManager/Models/UpdateAssessmentFrameworkShareResponse.cs` |
| `UpdateAssessmentFrameworkShareError` | `src/AmazonAuditManager/Errors/UpdateAssessmentFrameworkShareError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

