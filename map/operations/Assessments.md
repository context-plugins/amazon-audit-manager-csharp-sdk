<!-- Generated file — do not edit; regenerated with the SDK. -->

# Assessments — operations

Accessor: `client.Assessments` · Source: `src/AmazonAuditManager/Api/Assessments.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAssessment(CreateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAssessmentResponse`
- **Result**: `Task<ApiResult<CreateAssessmentResponse, CreateAssessmentError>> CreateAssessmentAsResult(CreateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAssessmentRequest` | `src/AmazonAuditManager/Requests/Assessments/CreateAssessmentRequest.cs` |
| `AssessmentsRequest` | `src/AmazonAuditManager/Models/AssessmentsRequest.cs` |
| `CreateAssessmentResponse` | `src/AmazonAuditManager/Models/CreateAssessmentResponse.cs` |
| `CreateAssessmentError` | `src/AmazonAuditManager/Errors/CreateAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuditManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### DeleteAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAssessment(DeleteAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentError>> DeleteAssessmentAsResult(DeleteAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssessmentRequest` | `src/AmazonAuditManager/Requests/Assessments/DeleteAssessmentRequest.cs` |
| `DeleteAssessmentError` | `src/AmazonAuditManager/Errors/DeleteAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `GetAssessment(GetAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `GetAssessmentResponse`
- **Result**: `Task<ApiResult<GetAssessmentResponse, GetAssessmentError>> GetAssessmentAsResult(GetAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssessmentRequest` | `src/AmazonAuditManager/Requests/Assessments/GetAssessmentRequest.cs` |
| `GetAssessmentResponse` | `src/AmazonAuditManager/Models/GetAssessmentResponse.cs` |
| `GetAssessmentError` | `src/AmazonAuditManager/Errors/GetAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListAssessments

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessments(ListAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `status` ← `Status`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssessmentsResponse`
- **Result**: `Task<ApiResult<ListAssessmentsResponse, ListAssessmentsError>> ListAssessmentsAsResult(ListAssessmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentsRequest` | `src/AmazonAuditManager/Requests/Assessments/ListAssessmentsRequest.cs` |
| `StatusListAssessments` | `src/AmazonAuditManager/Models/Enums/StatusListAssessments.cs` |
| `ListAssessmentsResponse` | `src/AmazonAuditManager/Models/ListAssessmentsResponse.cs` |
| `ListAssessmentsError` | `src/AmazonAuditManager/Errors/ListAssessmentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessment(UpdateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `UpdateAssessmentResponse`
- **Result**: `Task<ApiResult<UpdateAssessmentResponse, UpdateAssessmentError>> UpdateAssessmentAsResult(UpdateAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentRequest` | `src/AmazonAuditManager/Requests/Assessments/UpdateAssessmentRequest.cs` |
| `AssessmentsRequestUpdateAssessment` | `src/AmazonAuditManager/Models/AssessmentsRequestUpdateAssessment.cs` |
| `UpdateAssessmentResponse` | `src/AmazonAuditManager/Models/UpdateAssessmentResponse.cs` |
| `UpdateAssessmentError` | `src/AmazonAuditManager/Errors/UpdateAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuditManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateAssessmentStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessmentStatus(UpdateAssessmentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `UpdateAssessmentStatusResponse`
- **Result**: `Task<ApiResult<UpdateAssessmentStatusResponse, UpdateAssessmentStatusError>> UpdateAssessmentStatusAsResult(UpdateAssessmentStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentStatusRequest` | `src/AmazonAuditManager/Requests/Assessments/UpdateAssessmentStatusRequest.cs` |
| `AssessmentsStatusRequest` | `src/AmazonAuditManager/Models/AssessmentsStatusRequest.cs` |
| `UpdateAssessmentStatusResponse` | `src/AmazonAuditManager/Models/UpdateAssessmentStatusResponse.cs` |
| `UpdateAssessmentStatusError` | `src/AmazonAuditManager/Errors/UpdateAssessmentStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

