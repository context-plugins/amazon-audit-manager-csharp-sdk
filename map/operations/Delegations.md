<!-- Generated file — do not edit; regenerated with the SDK. -->

# Delegations — operations

Accessor: `client.Delegations` · Source: `src/AmazonAuditManager/Api/Delegations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchCreateDelegationByAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateDelegationByAssessment(BatchCreateDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `BatchCreateDelegationByAssessmentResponse`
- **Result**: `Task<ApiResult<BatchCreateDelegationByAssessmentResponse, BatchCreateDelegationByAssessmentApiError>> BatchCreateDelegationByAssessmentAsResult(BatchCreateDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchCreateDelegationByAssessmentApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateDelegationByAssessmentRequest` | `src/AmazonAuditManager/Requests/Delegations/BatchCreateDelegationByAssessmentRequest.cs` |
| `AssessmentsDelegationsRequest` | `src/AmazonAuditManager/Models/AssessmentsDelegationsRequest.cs` |
| `BatchCreateDelegationByAssessmentResponse` | `src/AmazonAuditManager/Models/BatchCreateDelegationByAssessmentResponse.cs` |
| `BatchCreateDelegationByAssessmentApiError` | `src/AmazonAuditManager/Errors/BatchCreateDelegationByAssessmentApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### BatchDeleteDelegationByAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteDelegationByAssessment(BatchDeleteDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `BatchDeleteDelegationByAssessmentResponse`
- **Result**: `Task<ApiResult<BatchDeleteDelegationByAssessmentResponse, BatchDeleteDelegationByAssessmentApiError>> BatchDeleteDelegationByAssessmentAsResult(BatchDeleteDelegationByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteDelegationByAssessmentApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteDelegationByAssessmentRequest` | `src/AmazonAuditManager/Requests/Delegations/BatchDeleteDelegationByAssessmentRequest.cs` |
| `AssessmentsDelegationsRequestBatchDeleteDelegationByAssessment` | `src/AmazonAuditManager/Models/AssessmentsDelegationsRequestBatchDeleteDelegationByAssessment.cs` |
| `BatchDeleteDelegationByAssessmentResponse` | `src/AmazonAuditManager/Models/BatchDeleteDelegationByAssessmentResponse.cs` |
| `BatchDeleteDelegationByAssessmentApiError` | `src/AmazonAuditManager/Errors/BatchDeleteDelegationByAssessmentApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetDelegations

- **Auth**: `options.Sigv4`
- **Signature**: `GetDelegations(GetDelegationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetDelegationsResponse`
- **Result**: `Task<ApiResult<GetDelegationsResponse, GetDelegationsError>> GetDelegationsAsResult(GetDelegationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDelegationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDelegationsRequest` | `src/AmazonAuditManager/Requests/Delegations/GetDelegationsRequest.cs` |
| `GetDelegationsResponse` | `src/AmazonAuditManager/Models/GetDelegationsResponse.cs` |
| `GetDelegationsError` | `src/AmazonAuditManager/Errors/GetDelegationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

