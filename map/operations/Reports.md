<!-- Generated file — do not edit; regenerated with the SDK. -->

# Reports — operations

Accessor: `client.Reports` · Source: `src/AmazonAuditManager/Api/Reports.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssessmentReport

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssessmentReport(CreateAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `CreateAssessmentReportResponse`
- **Result**: `Task<ApiResult<CreateAssessmentReportResponse, CreateAssessmentReportError>> CreateAssessmentReportAsResult(CreateAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssessmentReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssessmentReportRequest` | `src/AmazonAuditManager/Requests/Reports/CreateAssessmentReportRequest.cs` |
| `AssessmentsReportsRequest` | `src/AmazonAuditManager/Models/AssessmentsReportsRequest.cs` |
| `CreateAssessmentReportResponse` | `src/AmazonAuditManager/Models/CreateAssessmentReportResponse.cs` |
| `CreateAssessmentReportError` | `src/AmazonAuditManager/Errors/CreateAssessmentReportError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### DeleteAssessmentReport

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessmentReport(DeleteAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `AssessmentReportId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentReportError>> DeleteAssessmentReportAsResult(DeleteAssessmentReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentReportRequest` | `src/AmazonAuditManager/Requests/Reports/DeleteAssessmentReportRequest.cs` |
| `DeleteAssessmentReportError` | `src/AmazonAuditManager/Errors/DeleteAssessmentReportError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListAssessmentReports

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentReports(ListAssessmentReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssessmentReportsResponse`
- **Result**: `Task<ApiResult<ListAssessmentReportsResponse, ListAssessmentReportsError>> ListAssessmentReportsAsResult(ListAssessmentReportsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentReportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentReportsRequest` | `src/AmazonAuditManager/Requests/Reports/ListAssessmentReportsRequest.cs` |
| `ListAssessmentReportsResponse` | `src/AmazonAuditManager/Models/ListAssessmentReportsResponse.cs` |
| `ListAssessmentReportsError` | `src/AmazonAuditManager/Errors/ListAssessmentReportsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

