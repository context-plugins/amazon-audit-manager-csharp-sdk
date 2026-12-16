<!-- Generated file — do not edit; regenerated with the SDK. -->

# SettingsApi — operations

Accessor: `client.SettingsApi` · Source: `src/AmazonAuditManager/Api/SettingsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetSettings(GetSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Attribute`
- **Returns**: `GetSettingsResponse`
- **Result**: `Task<ApiResult<GetSettingsResponse, GetSettingsError>> GetSettingsAsResult(GetSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSettingsRequest` | `src/AmazonAuditManager/Requests/SettingsApi/GetSettingsRequest.cs` |
| `AttributeEnum` | `src/AmazonAuditManager/Models/Enums/AttributeEnum.cs` |
| `GetSettingsResponse` | `src/AmazonAuditManager/Models/GetSettingsResponse.cs` |
| `GetSettingsError` | `src/AmazonAuditManager/Errors/GetSettingsError.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### UpdateSettings

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateSettings(UpdateSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateSettingsResponse`
- **Result**: `Task<ApiResult<UpdateSettingsResponse, UpdateSettingsError>> UpdateSettingsAsResult(UpdateSettingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateSettingsRequest` | `src/AmazonAuditManager/Requests/SettingsApi/UpdateSettingsRequest.cs` |
| `SettingsRequest` | `src/AmazonAuditManager/Models/SettingsRequest.cs` |
| `UpdateSettingsResponse` | `src/AmazonAuditManager/Models/UpdateSettingsResponse.cs` |
| `UpdateSettingsError` | `src/AmazonAuditManager/Errors/UpdateSettingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

