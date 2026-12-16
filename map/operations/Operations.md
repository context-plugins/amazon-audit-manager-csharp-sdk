<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonAuditManager/Api/Operations.cs` · 16 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateAssessmentReportEvidenceFolder

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateAssessmentReportEvidenceFolder(AssociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateAssessmentReportEvidenceFolderError>> AssociateAssessmentReportEvidenceFolderAsResult(AssociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateAssessmentReportEvidenceFolderError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateAssessmentReportEvidenceFolderRequest` | `src/AmazonAuditManager/Requests/Operations/AssociateAssessmentReportEvidenceFolderRequest.cs` |
| `AssessmentsAssociateToAssessmentReportRequest` | `src/AmazonAuditManager/Models/AssessmentsAssociateToAssessmentReportRequest.cs` |
| `AssociateAssessmentReportEvidenceFolderError` | `src/AmazonAuditManager/Errors/AssociateAssessmentReportEvidenceFolderError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### BatchAssociateAssessmentReportEvidence

- **Auth**: `options.Sigv4`
- **Signature**: `BatchAssociateAssessmentReportEvidence(BatchAssociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `BatchAssociateAssessmentReportEvidenceResponse`
- **Result**: `Task<ApiResult<BatchAssociateAssessmentReportEvidenceResponse, BatchAssociateAssessmentReportEvidenceError>> BatchAssociateAssessmentReportEvidenceAsResult(BatchAssociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchAssociateAssessmentReportEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchAssociateAssessmentReportEvidenceRequest` | `src/AmazonAuditManager/Requests/Operations/BatchAssociateAssessmentReportEvidenceRequest.cs` |
| `AssessmentsBatchAssociateToAssessmentReportRequest` | `src/AmazonAuditManager/Models/AssessmentsBatchAssociateToAssessmentReportRequest.cs` |
| `BatchAssociateAssessmentReportEvidenceResponse` | `src/AmazonAuditManager/Models/BatchAssociateAssessmentReportEvidenceResponse.cs` |
| `BatchAssociateAssessmentReportEvidenceError` | `src/AmazonAuditManager/Errors/BatchAssociateAssessmentReportEvidenceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### BatchDisassociateAssessmentReportEvidence

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDisassociateAssessmentReportEvidence(BatchDisassociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `BatchDisassociateAssessmentReportEvidenceResponse`
- **Result**: `Task<ApiResult<BatchDisassociateAssessmentReportEvidenceResponse, BatchDisassociateAssessmentReportEvidenceError>> BatchDisassociateAssessmentReportEvidenceAsResult(BatchDisassociateAssessmentReportEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDisassociateAssessmentReportEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDisassociateAssessmentReportEvidenceRequest` | `src/AmazonAuditManager/Requests/Operations/BatchDisassociateAssessmentReportEvidenceRequest.cs` |
| `AssessmentsBatchDisassociateFromAssessmentReportRequest` | `src/AmazonAuditManager/Models/AssessmentsBatchDisassociateFromAssessmentReportRequest.cs` |
| `BatchDisassociateAssessmentReportEvidenceResponse` | `src/AmazonAuditManager/Models/BatchDisassociateAssessmentReportEvidenceResponse.cs` |
| `BatchDisassociateAssessmentReportEvidenceError` | `src/AmazonAuditManager/Errors/BatchDisassociateAssessmentReportEvidenceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### DisassociateAssessmentReportEvidenceFolder

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateAssessmentReportEvidenceFolder(DisassociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateAssessmentReportEvidenceFolderError>> DisassociateAssessmentReportEvidenceFolderAsResult(DisassociateAssessmentReportEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateAssessmentReportEvidenceFolderError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateAssessmentReportEvidenceFolderRequest` | `src/AmazonAuditManager/Requests/Operations/DisassociateAssessmentReportEvidenceFolderRequest.cs` |
| `AssessmentsDisassociateFromAssessmentReportRequest` | `src/AmazonAuditManager/Models/AssessmentsDisassociateFromAssessmentReportRequest.cs` |
| `DisassociateAssessmentReportEvidenceFolderError` | `src/AmazonAuditManager/Errors/DisassociateAssessmentReportEvidenceFolderError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetAssessmentReportUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssessmentReportUrl(GetAssessmentReportUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentReportId`, `AssessmentId`
- **Returns**: `GetAssessmentReportUrlResponse`
- **Result**: `Task<ApiResult<GetAssessmentReportUrlResponse, GetAssessmentReportUrlError>> GetAssessmentReportUrlAsResult(GetAssessmentReportUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssessmentReportUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssessmentReportUrlRequest` | `src/AmazonAuditManager/Requests/Operations/GetAssessmentReportUrlRequest.cs` |
| `GetAssessmentReportUrlResponse` | `src/AmazonAuditManager/Models/GetAssessmentReportUrlResponse.cs` |
| `GetAssessmentReportUrlError` | `src/AmazonAuditManager/Errors/GetAssessmentReportUrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetChangeLogs

- **Auth**: `options.Sigv4`
- **Signature**: `GetChangeLogs(GetChangeLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Query params (wire ← C#)**: `controlSetId` ← `ControlSetId`, `controlId` ← `ControlId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetChangeLogsResponse`
- **Result**: `Task<ApiResult<GetChangeLogsResponse, GetChangeLogsError>> GetChangeLogsAsResult(GetChangeLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetChangeLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetChangeLogsRequest` | `src/AmazonAuditManager/Requests/Operations/GetChangeLogsRequest.cs` |
| `GetChangeLogsResponse` | `src/AmazonAuditManager/Models/GetChangeLogsResponse.cs` |
| `GetChangeLogsError` | `src/AmazonAuditManager/Errors/GetChangeLogsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidenceFileUploadUrl

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidenceFileUploadUrl(GetEvidenceFileUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FileName`
- **Query params (wire ← C#)**: `fileName` ← `FileName`
- **Returns**: `GetEvidenceFileUploadUrlResponse`
- **Result**: `Task<ApiResult<GetEvidenceFileUploadUrlResponse, GetEvidenceFileUploadUrlError>> GetEvidenceFileUploadUrlAsResult(GetEvidenceFileUploadUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceFileUploadUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceFileUploadUrlRequest` | `src/AmazonAuditManager/Requests/Operations/GetEvidenceFileUploadUrlRequest.cs` |
| `GetEvidenceFileUploadUrlResponse` | `src/AmazonAuditManager/Models/GetEvidenceFileUploadUrlResponse.cs` |
| `GetEvidenceFileUploadUrlError` | `src/AmazonAuditManager/Errors/GetEvidenceFileUploadUrlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonAuditManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidenceFolder

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidenceFolder(GetEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `EvidenceFolderId`
- **Returns**: `GetEvidenceFolderResponse`
- **Result**: `Task<ApiResult<GetEvidenceFolderResponse, GetEvidenceFolderError>> GetEvidenceFolderAsResult(GetEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceFolderError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceFolderRequest` | `src/AmazonAuditManager/Requests/Operations/GetEvidenceFolderRequest.cs` |
| `GetEvidenceFolderResponse` | `src/AmazonAuditManager/Models/GetEvidenceFolderResponse.cs` |
| `GetEvidenceFolderError` | `src/AmazonAuditManager/Errors/GetEvidenceFolderError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidenceFoldersByAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidenceFoldersByAssessment(GetEvidenceFoldersByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetEvidenceFoldersByAssessmentResponse`
- **Result**: `Task<ApiResult<GetEvidenceFoldersByAssessmentResponse, GetEvidenceFoldersByAssessmentError>> GetEvidenceFoldersByAssessmentAsResult(GetEvidenceFoldersByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceFoldersByAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceFoldersByAssessmentRequest` | `src/AmazonAuditManager/Requests/Operations/GetEvidenceFoldersByAssessmentRequest.cs` |
| `GetEvidenceFoldersByAssessmentResponse` | `src/AmazonAuditManager/Models/GetEvidenceFoldersByAssessmentResponse.cs` |
| `GetEvidenceFoldersByAssessmentError` | `src/AmazonAuditManager/Errors/GetEvidenceFoldersByAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidenceFoldersByAssessmentControl2

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidenceFoldersByAssessmentControl2(GetEvidenceFoldersByAssessmentControl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `ControlId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetEvidenceFoldersByAssessmentControlResponse`
- **Result**: `Task<ApiResult<GetEvidenceFoldersByAssessmentControlResponse, GetEvidenceFoldersByAssessmentControl2Error>> GetEvidenceFoldersByAssessmentControl2AsResult(GetEvidenceFoldersByAssessmentControl2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceFoldersByAssessmentControl2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceFoldersByAssessmentControl2Request` | `src/AmazonAuditManager/Requests/Operations/GetEvidenceFoldersByAssessmentControl2Request.cs` |
| `GetEvidenceFoldersByAssessmentControlResponse` | `src/AmazonAuditManager/Models/GetEvidenceFoldersByAssessmentControlResponse.cs` |
| `GetEvidenceFoldersByAssessmentControl2Error` | `src/AmazonAuditManager/Errors/GetEvidenceFoldersByAssessmentControl2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetServicesInScope

- **Auth**: `options.Sigv4`
- **Signature**: `GetServicesInScope(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetServicesInScopeResponse`
- **Result**: `Task<ApiResult<GetServicesInScopeResponse, GetServicesInScopeError>> GetServicesInScopeAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServicesInScopeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServicesInScopeResponse` | `src/AmazonAuditManager/Models/GetServicesInScopeResponse.cs` |
| `GetServicesInScopeError` | `src/AmazonAuditManager/Errors/GetServicesInScopeError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListKeywordsForDataSource

- **Auth**: `options.Sigv4`
- **Signature**: `ListKeywordsForDataSource(ListKeywordsForDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Source`
- **Query params (wire ← C#)**: `source` ← `Source`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListKeywordsForDataSourceResponse`
- **Result**: `Task<ApiResult<ListKeywordsForDataSourceResponse, ListKeywordsForDataSourceError>> ListKeywordsForDataSourceAsResult(ListKeywordsForDataSourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListKeywordsForDataSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListKeywordsForDataSourceRequest` | `src/AmazonAuditManager/Requests/Operations/ListKeywordsForDataSourceRequest.cs` |
| `Source` | `src/AmazonAuditManager/Models/Enums/Source.cs` |
| `ListKeywordsForDataSourceResponse` | `src/AmazonAuditManager/Models/ListKeywordsForDataSourceResponse.cs` |
| `ListKeywordsForDataSourceError` | `src/AmazonAuditManager/Errors/ListKeywordsForDataSourceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListNotifications

- **Auth**: `options.Sigv4`
- **Signature**: `ListNotifications(ListNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListNotificationsResponse`
- **Result**: `Task<ApiResult<ListNotificationsResponse, ListNotificationsError>> ListNotificationsAsResult(ListNotificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNotificationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotificationsRequest` | `src/AmazonAuditManager/Requests/Operations/ListNotificationsRequest.cs` |
| `ListNotificationsResponse` | `src/AmazonAuditManager/Models/ListNotificationsResponse.cs` |
| `ListNotificationsError` | `src/AmazonAuditManager/Errors/ListNotificationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### StartAssessmentFrameworkShare

- **Auth**: `options.Sigv4`
- **Signature**: `StartAssessmentFrameworkShare(StartAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `FrameworkId`
- **Returns**: `StartAssessmentFrameworkShareResponse`
- **Result**: `Task<ApiResult<StartAssessmentFrameworkShareResponse, StartAssessmentFrameworkShareError>> StartAssessmentFrameworkShareAsResult(StartAssessmentFrameworkShareRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartAssessmentFrameworkShareError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartAssessmentFrameworkShareRequest` | `src/AmazonAuditManager/Requests/Operations/StartAssessmentFrameworkShareRequest.cs` |
| `AssessmentFrameworksShareRequestsRequest` | `src/AmazonAuditManager/Models/AssessmentFrameworksShareRequestsRequest.cs` |
| `StartAssessmentFrameworkShareResponse` | `src/AmazonAuditManager/Models/StartAssessmentFrameworkShareResponse.cs` |
| `StartAssessmentFrameworkShareError` | `src/AmazonAuditManager/Errors/StartAssessmentFrameworkShareError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateAssessmentControlSetStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessmentControlSetStatus(UpdateAssessmentControlSetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`
- **Returns**: `UpdateAssessmentControlSetStatusResponse`
- **Result**: `Task<ApiResult<UpdateAssessmentControlSetStatusResponse, UpdateAssessmentControlSetStatusError>> UpdateAssessmentControlSetStatusAsResult(UpdateAssessmentControlSetStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentControlSetStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentControlSetStatusRequest` | `src/AmazonAuditManager/Requests/Operations/UpdateAssessmentControlSetStatusRequest.cs` |
| `AssessmentsControlSetsStatusRequest` | `src/AmazonAuditManager/Models/AssessmentsControlSetsStatusRequest.cs` |
| `UpdateAssessmentControlSetStatusResponse` | `src/AmazonAuditManager/Models/UpdateAssessmentControlSetStatusResponse.cs` |
| `UpdateAssessmentControlSetStatusError` | `src/AmazonAuditManager/Errors/UpdateAssessmentControlSetStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ValidateAssessmentReportIntegrity

- **Auth**: `options.Sigv4`
- **Signature**: `ValidateAssessmentReportIntegrity(ValidateAssessmentReportIntegrityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ValidateAssessmentReportIntegrityResponse`
- **Result**: `Task<ApiResult<ValidateAssessmentReportIntegrityResponse, ValidateAssessmentReportIntegrityError>> ValidateAssessmentReportIntegrityAsResult(ValidateAssessmentReportIntegrityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ValidateAssessmentReportIntegrityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ValidateAssessmentReportIntegrityRequest` | `src/AmazonAuditManager/Requests/Operations/ValidateAssessmentReportIntegrityRequest.cs` |
| `AssessmentReportsIntegrityRequest` | `src/AmazonAuditManager/Models/AssessmentReportsIntegrityRequest.cs` |
| `ValidateAssessmentReportIntegrityResponse` | `src/AmazonAuditManager/Models/ValidateAssessmentReportIntegrityResponse.cs` |
| `ValidateAssessmentReportIntegrityError` | `src/AmazonAuditManager/Errors/ValidateAssessmentReportIntegrityError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

