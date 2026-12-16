<!-- Generated file — do not edit; regenerated with the SDK. -->

# EvidenceApi — operations

Accessor: `client.EvidenceApi` · Source: `src/AmazonAuditManager/Api/EvidenceApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchImportEvidenceToAssessmentControl

- **Auth**: `options.Sigv4`
- **Signature**: `BatchImportEvidenceToAssessmentControl(BatchImportEvidenceToAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `ControlId`
- **Returns**: `BatchImportEvidenceToAssessmentControlResponse`
- **Result**: `Task<ApiResult<BatchImportEvidenceToAssessmentControlResponse, BatchImportEvidenceToAssessmentControlApiError>> BatchImportEvidenceToAssessmentControlAsResult(BatchImportEvidenceToAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchImportEvidenceToAssessmentControlApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchImportEvidenceToAssessmentControlRequest` | `src/AmazonAuditManager/Requests/EvidenceApi/BatchImportEvidenceToAssessmentControlRequest.cs` |
| `AssessmentsControlSetsControlsControlIdEvidenceRequest` | `src/AmazonAuditManager/Models/AssessmentsControlSetsControlsControlIdEvidenceRequest.cs` |
| `BatchImportEvidenceToAssessmentControlResponse` | `src/AmazonAuditManager/Models/BatchImportEvidenceToAssessmentControlResponse.cs` |
| `BatchImportEvidenceToAssessmentControlApiError` | `src/AmazonAuditManager/Errors/BatchImportEvidenceToAssessmentControlApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuditManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidence

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidence(GetEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `EvidenceFolderId`, `EvidenceId`
- **Returns**: `GetEvidenceResponse`
- **Result**: `Task<ApiResult<GetEvidenceResponse, GetEvidenceError>> GetEvidenceAsResult(GetEvidenceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceRequest` | `src/AmazonAuditManager/Requests/EvidenceApi/GetEvidenceRequest.cs` |
| `GetEvidenceResponse` | `src/AmazonAuditManager/Models/GetEvidenceResponse.cs` |
| `GetEvidenceError` | `src/AmazonAuditManager/Errors/GetEvidenceError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidenceByEvidenceFolder

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidenceByEvidenceFolder(GetEvidenceByEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `EvidenceFolderId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetEvidenceByEvidenceFolderResponse`
- **Result**: `Task<ApiResult<GetEvidenceByEvidenceFolderResponse, GetEvidenceByEvidenceFolderError>> GetEvidenceByEvidenceFolderAsResult(GetEvidenceByEvidenceFolderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceByEvidenceFolderError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceByEvidenceFolderRequest` | `src/AmazonAuditManager/Requests/EvidenceApi/GetEvidenceByEvidenceFolderRequest.cs` |
| `GetEvidenceByEvidenceFolderResponse` | `src/AmazonAuditManager/Models/GetEvidenceByEvidenceFolderResponse.cs` |
| `GetEvidenceByEvidenceFolderError` | `src/AmazonAuditManager/Errors/GetEvidenceByEvidenceFolderError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetEvidenceFoldersByAssessmentControl

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvidenceFoldersByAssessmentControl(GetEvidenceFoldersByAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `ControlId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `GetEvidenceFoldersByAssessmentControlResponse`
- **Result**: `Task<ApiResult<GetEvidenceFoldersByAssessmentControlResponse, GetEvidenceFoldersByAssessmentControlError>> GetEvidenceFoldersByAssessmentControlAsResult(GetEvidenceFoldersByAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEvidenceFoldersByAssessmentControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEvidenceFoldersByAssessmentControlRequest` | `src/AmazonAuditManager/Requests/EvidenceApi/GetEvidenceFoldersByAssessmentControlRequest.cs` |
| `GetEvidenceFoldersByAssessmentControlResponse` | `src/AmazonAuditManager/Models/GetEvidenceFoldersByAssessmentControlResponse.cs` |
| `GetEvidenceFoldersByAssessmentControlError` | `src/AmazonAuditManager/Errors/GetEvidenceFoldersByAssessmentControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

