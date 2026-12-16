<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightsApi — operations

Accessor: `client.InsightsApi` · Source: `src/AmazonAuditManager/Api/InsightsApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetInsights

- **Auth**: `options.Sigv4`
- **Signature**: `GetInsights(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetInsightsResponse`
- **Result**: `Task<ApiResult<GetInsightsResponse, GetInsightsError>> GetInsightsAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInsightsResponse` | `src/AmazonAuditManager/Models/GetInsightsResponse.cs` |
| `GetInsightsError` | `src/AmazonAuditManager/Errors/GetInsightsError.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetInsightsByAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `GetInsightsByAssessment(GetInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Returns**: `GetInsightsByAssessmentResponse`
- **Result**: `Task<ApiResult<GetInsightsByAssessmentResponse, GetInsightsByAssessmentError>> GetInsightsByAssessmentAsResult(GetInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInsightsByAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInsightsByAssessmentRequest` | `src/AmazonAuditManager/Requests/InsightsApi/GetInsightsByAssessmentRequest.cs` |
| `GetInsightsByAssessmentResponse` | `src/AmazonAuditManager/Models/GetInsightsByAssessmentResponse.cs` |
| `GetInsightsByAssessmentError` | `src/AmazonAuditManager/Errors/GetInsightsByAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListAssessmentControlInsightsByControlDomain

- **Auth**: `options.Sigv4`
- **Signature**: `ListAssessmentControlInsightsByControlDomain(ListAssessmentControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ControlDomainId`, `AssessmentId`
- **Query params (wire ← C#)**: `controlDomainId` ← `ControlDomainId`, `assessmentId` ← `AssessmentId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListAssessmentControlInsightsByControlDomainResponse`
- **Result**: `Task<ApiResult<ListAssessmentControlInsightsByControlDomainResponse, ListAssessmentControlInsightsByControlDomainError>> ListAssessmentControlInsightsByControlDomainAsResult(ListAssessmentControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssessmentControlInsightsByControlDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssessmentControlInsightsByControlDomainRequest` | `src/AmazonAuditManager/Requests/InsightsApi/ListAssessmentControlInsightsByControlDomainRequest.cs` |
| `ListAssessmentControlInsightsByControlDomainResponse` | `src/AmazonAuditManager/Models/ListAssessmentControlInsightsByControlDomainResponse.cs` |
| `ListAssessmentControlInsightsByControlDomainError` | `src/AmazonAuditManager/Errors/ListAssessmentControlInsightsByControlDomainError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListControlDomainInsights

- **Auth**: `options.Sigv4`
- **Signature**: `ListControlDomainInsights(ListControlDomainInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListControlDomainInsightsResponse`
- **Result**: `Task<ApiResult<ListControlDomainInsightsResponse, ListControlDomainInsightsError>> ListControlDomainInsightsAsResult(ListControlDomainInsightsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListControlDomainInsightsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListControlDomainInsightsRequest` | `src/AmazonAuditManager/Requests/InsightsApi/ListControlDomainInsightsRequest.cs` |
| `ListControlDomainInsightsResponse` | `src/AmazonAuditManager/Models/ListControlDomainInsightsResponse.cs` |
| `ListControlDomainInsightsError` | `src/AmazonAuditManager/Errors/ListControlDomainInsightsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListControlDomainInsightsByAssessment

- **Auth**: `options.Sigv4`
- **Signature**: `ListControlDomainInsightsByAssessment(ListControlDomainInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssessmentId`
- **Query params (wire ← C#)**: `assessmentId` ← `AssessmentId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListControlDomainInsightsByAssessmentResponse`
- **Result**: `Task<ApiResult<ListControlDomainInsightsByAssessmentResponse, ListControlDomainInsightsByAssessmentError>> ListControlDomainInsightsByAssessmentAsResult(ListControlDomainInsightsByAssessmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListControlDomainInsightsByAssessmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListControlDomainInsightsByAssessmentRequest` | `src/AmazonAuditManager/Requests/InsightsApi/ListControlDomainInsightsByAssessmentRequest.cs` |
| `ListControlDomainInsightsByAssessmentResponse` | `src/AmazonAuditManager/Models/ListControlDomainInsightsByAssessmentResponse.cs` |
| `ListControlDomainInsightsByAssessmentError` | `src/AmazonAuditManager/Errors/ListControlDomainInsightsByAssessmentError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### ListControlInsightsByControlDomain

- **Auth**: `options.Sigv4`
- **Signature**: `ListControlInsightsByControlDomain(ListControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ControlDomainId`
- **Query params (wire ← C#)**: `controlDomainId` ← `ControlDomainId`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListControlInsightsByControlDomainResponse`
- **Result**: `Task<ApiResult<ListControlInsightsByControlDomainResponse, ListControlInsightsByControlDomainError>> ListControlInsightsByControlDomainAsResult(ListControlInsightsByControlDomainRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListControlInsightsByControlDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListControlInsightsByControlDomainRequest` | `src/AmazonAuditManager/Requests/InsightsApi/ListControlInsightsByControlDomainRequest.cs` |
| `ListControlInsightsByControlDomainResponse` | `src/AmazonAuditManager/Models/ListControlInsightsByControlDomainResponse.cs` |
| `ListControlInsightsByControlDomainError` | `src/AmazonAuditManager/Errors/ListControlInsightsByControlDomainError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

