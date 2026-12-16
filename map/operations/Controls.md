<!-- Generated file — do not edit; regenerated with the SDK. -->

# Controls — operations

Accessor: `client.Controls` · Source: `src/AmazonAuditManager/Api/Controls.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateControl

- **Auth**: `options.Sigv4`
- **Signature**: `CreateControl(CreateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateControlResponse`
- **Result**: `Task<ApiResult<CreateControlResponse, CreateControlError>> CreateControlAsResult(CreateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateControlRequest` | `src/AmazonAuditManager/Requests/Controls/CreateControlRequest.cs` |
| `ControlsRequest` | `src/AmazonAuditManager/Models/ControlsRequest.cs` |
| `CreateControlResponse` | `src/AmazonAuditManager/Models/CreateControlResponse.cs` |
| `CreateControlError` | `src/AmazonAuditManager/Errors/CreateControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAuditManager/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### DeleteControl

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteControl(DeleteControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ControlId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteControlError>> DeleteControlAsResult(DeleteControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteControlRequest` | `src/AmazonAuditManager/Requests/Controls/DeleteControlRequest.cs` |
| `DeleteControlError` | `src/AmazonAuditManager/Errors/DeleteControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetControl

- **Auth**: `options.Sigv4`
- **Signature**: `GetControl(GetControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ControlId`
- **Returns**: `GetControlResponse`
- **Result**: `Task<ApiResult<GetControlResponse, GetControlError>> GetControlAsResult(GetControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetControlRequest` | `src/AmazonAuditManager/Requests/Controls/GetControlRequest.cs` |
| `GetControlResponse` | `src/AmazonAuditManager/Models/GetControlResponse.cs` |
| `GetControlError` | `src/AmazonAuditManager/Errors/GetControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListControls

- **Auth**: `options.Sigv4`
- **Signature**: `ListControls(ListControlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ControlType`
- **Query params (wire ← C#)**: `controlType` ← `ControlType`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `controlCatalogId` ← `ControlCatalogId`
- **Returns**: `ListControlsResponse`
- **Result**: `Task<ApiResult<ListControlsResponse, ListControlsError>> ListControlsAsResult(ListControlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListControlsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListControlsRequest` | `src/AmazonAuditManager/Requests/Controls/ListControlsRequest.cs` |
| `ControlType` | `src/AmazonAuditManager/Models/Enums/ControlType.cs` |
| `ListControlsResponse` | `src/AmazonAuditManager/Models/ListControlsResponse.cs` |
| `ListControlsError` | `src/AmazonAuditManager/Errors/ListControlsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateAssessmentControl

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAssessmentControl(UpdateAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`, `ControlSetId`, `ControlId`
- **Returns**: `UpdateAssessmentControlResponse`
- **Result**: `Task<ApiResult<UpdateAssessmentControlResponse, UpdateAssessmentControlError>> UpdateAssessmentControlAsResult(UpdateAssessmentControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssessmentControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssessmentControlRequest` | `src/AmazonAuditManager/Requests/Controls/UpdateAssessmentControlRequest.cs` |
| `AssessmentsControlSetsControlsControlIdRequest` | `src/AmazonAuditManager/Models/AssessmentsControlSetsControlsControlIdRequest.cs` |
| `UpdateAssessmentControlResponse` | `src/AmazonAuditManager/Models/UpdateAssessmentControlResponse.cs` |
| `UpdateAssessmentControlError` | `src/AmazonAuditManager/Errors/UpdateAssessmentControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateControl

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateControl(UpdateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ControlId`
- **Returns**: `UpdateControlResponse`
- **Result**: `Task<ApiResult<UpdateControlResponse, UpdateControlError>> UpdateControlAsResult(UpdateControlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateControlError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateControlRequest` | `src/AmazonAuditManager/Requests/Controls/UpdateControlRequest.cs` |
| `ControlsRequestUpdateControl` | `src/AmazonAuditManager/Models/ControlsRequestUpdateControl.cs` |
| `UpdateControlResponse` | `src/AmazonAuditManager/Models/UpdateControlResponse.cs` |
| `UpdateControlError` | `src/AmazonAuditManager/Errors/UpdateControlError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

