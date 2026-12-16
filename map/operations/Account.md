<!-- Generated file — do not edit; regenerated with the SDK. -->

# Account — operations

Accessor: `client.Account` · Source: `src/AmazonAuditManager/Api/Account.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeregisterAccountResponse`
- **Result**: `Task<ApiResult<DeregisterAccountResponse, DeregisterAccountError>> DeregisterAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterAccountResponse` | `src/AmazonAuditManager/Models/DeregisterAccountResponse.cs` |
| `DeregisterAccountError` | `src/AmazonAuditManager/Errors/DeregisterAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### DeregisterOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterOrganizationAdminAccount(DeregisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeregisterOrganizationAdminAccountError>> DeregisterOrganizationAdminAccountAsResult(DeregisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterOrganizationAdminAccountRequest` | `src/AmazonAuditManager/Requests/Account/DeregisterOrganizationAdminAccountRequest.cs` |
| `AccountDeregisterOrganizationAdminAccountRequest` | `src/AmazonAuditManager/Models/AccountDeregisterOrganizationAdminAccountRequest.cs` |
| `DeregisterOrganizationAdminAccountError` | `src/AmazonAuditManager/Errors/DeregisterOrganizationAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetAccountStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetAccountStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetAccountStatusResponse`
- **Result**: `Task<ApiResult<GetAccountStatusResponse, GetAccountStatusError>> GetAccountStatusAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAccountStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccountStatusResponse` | `src/AmazonAuditManager/Models/GetAccountStatusResponse.cs` |
| `GetAccountStatusError` | `src/AmazonAuditManager/Errors/GetAccountStatusError.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### GetOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `GetOrganizationAdminAccount(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetOrganizationAdminAccountResponse`
- **Result**: `Task<ApiResult<GetOrganizationAdminAccountResponse, GetOrganizationAdminAccountError>> GetOrganizationAdminAccountAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOrganizationAdminAccountResponse` | `src/AmazonAuditManager/Models/GetOrganizationAdminAccountResponse.cs` |
| `GetOrganizationAdminAccountError` | `src/AmazonAuditManager/Errors/GetOrganizationAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### RegisterAccount

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterAccount(RegisterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterAccountResponse`
- **Result**: `Task<ApiResult<RegisterAccountResponse, RegisterAccountError>> RegisterAccountAsResult(RegisterAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterAccountRequest` | `src/AmazonAuditManager/Requests/Account/RegisterAccountRequest.cs` |
| `AccountRegisterAccountRequest` | `src/AmazonAuditManager/Models/AccountRegisterAccountRequest.cs` |
| `RegisterAccountResponse` | `src/AmazonAuditManager/Models/RegisterAccountResponse.cs` |
| `RegisterAccountError` | `src/AmazonAuditManager/Errors/RegisterAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuditManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

### RegisterOrganizationAdminAccount

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterOrganizationAdminAccount(RegisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterOrganizationAdminAccountResponse`
- **Result**: `Task<ApiResult<RegisterOrganizationAdminAccountResponse, RegisterOrganizationAdminAccountError>> RegisterOrganizationAdminAccountAsResult(RegisterOrganizationAdminAccountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterOrganizationAdminAccountError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterOrganizationAdminAccountRequest` | `src/AmazonAuditManager/Requests/Account/RegisterOrganizationAdminAccountRequest.cs` |
| `AccountRegisterOrganizationAdminAccountRequest` | `src/AmazonAuditManager/Models/AccountRegisterOrganizationAdminAccountRequest.cs` |
| `RegisterOrganizationAdminAccountResponse` | `src/AmazonAuditManager/Models/RegisterOrganizationAdminAccountResponse.cs` |
| `RegisterOrganizationAdminAccountError` | `src/AmazonAuditManager/Errors/RegisterOrganizationAdminAccountError.cs` |
| `ValidationExceptionModel` | `src/AmazonAuditManager/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAuditManager/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAuditManager/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAuditManager/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAuditManager/Models/InternalServerException.cs` |

