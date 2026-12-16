using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonAuditManager.Core;
using AmazonAuditManager.Core.Exceptions;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Core.Request;
using AmazonAuditManager.Core.Response;
using AmazonAuditManager.Errors;
using AmazonAuditManager.Models;
using AmazonAuditManager.Requests.Account;

namespace AmazonAuditManager.Api;

public sealed class Account
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Account(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Deregister Account
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeregisterAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deregisters an account in Audit Manager. Before you deregister, you can use the UpdateSettings API operation to set your preferred data retention policy. By default, Audit Manager retains your data. If you want to delete your data, you can use the DeregistrationPolicy attribute to request the deletion of your data. For more information about data retention, see Data Protection in the Audit Manager User Guide.
    /// </remarks>
    public Task<DeregisterAccountResponse> DeregisterAccount(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/account/deregisterAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterAccountResponse>(),
            DeregisterAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Account
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeregisterAccountResponse"/> of <see cref="DeregisterAccountError"/> instance.</returns>
    /// <remarks>
    /// Deregisters an account in Audit Manager. Before you deregister, you can use the UpdateSettings API operation to set your preferred data retention policy. By default, Audit Manager retains your data. If you want to delete your data, you can use the DeregistrationPolicy attribute to request the deletion of your data. For more information about data retention, see Data Protection in the Audit Manager User Guide.
    /// </remarks>
    public Task<ApiResult<DeregisterAccountResponse, DeregisterAccountError>> DeregisterAccountAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/account/deregisterAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<DeregisterAccountResponse>(),
            DeregisterAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Organization Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeregisterOrganizationAdminAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Removes the specified Amazon Web Services account as a delegated administrator for Audit Manager. When you remove a delegated administrator from your Audit Manager settings, you continue to have access to the evidence that you previously collected under that account. This is also the case when you deregister a delegated administrator from Organizations. However, Audit Manager stops collecting and attaching evidence to that delegated administrator account moving forward. Keep in mind the following cleanup task if you use evidence finder: Before you use your management account to remove a delegated administrator, make sure that the current delegated administrator account signs in to Audit Manager and disables evidence finder first. Disabling evidence finder automatically deletes the event data store that was created in their account when they enabled evidence finder. If this task isn’t completed, the event data store remains in their account. In this case, we recommend that the original delegated administrator goes to CloudTrail Lake and manually deletes the event data store. This cleanup task is necessary to ensure that you don't end up with multiple event data stores. Audit Manager
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeregisterOrganizationAdminAccount(DeregisterOrganizationAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/account/deregisterOrganizationAdminAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeregisterOrganizationAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deregister Organization Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeregisterOrganizationAdminAccountError"/> instance.</returns>
    /// <remarks>
    /// Removes the specified Amazon Web Services account as a delegated administrator for Audit Manager. When you remove a delegated administrator from your Audit Manager settings, you continue to have access to the evidence that you previously collected under that account. This is also the case when you deregister a delegated administrator from Organizations. However, Audit Manager stops collecting and attaching evidence to that delegated administrator account moving forward. Keep in mind the following cleanup task if you use evidence finder: Before you use your management account to remove a delegated administrator, make sure that the current delegated administrator account signs in to Audit Manager and disables evidence finder first. Disabling evidence finder automatically deletes the event data store that was created in their account when they enabled evidence finder. If this task isn’t completed, the event data store remains in their account. In this case, we recommend that the original delegated administrator goes to CloudTrail Lake and manually deletes the event data store. This cleanup task is necessary to ensure that you don't end up with multiple event data stores. Audit Manager
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeregisterOrganizationAdminAccountError>> DeregisterOrganizationAdminAccountAsResult(DeregisterOrganizationAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/account/deregisterOrganizationAdminAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeregisterOrganizationAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account Status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAccountStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the registration status of an account in Audit Manager.
    /// </remarks>
    public Task<GetAccountStatusResponse> GetAccountStatus(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/account/status"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAccountStatusResponse>(),
            GetAccountStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Account Status
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAccountStatusResponse"/> of <see cref="GetAccountStatusError"/> instance.</returns>
    /// <remarks>
    /// Gets the registration status of an account in Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetAccountStatusResponse, GetAccountStatusError>> GetAccountStatusAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/account/status"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAccountStatusResponse>(),
            GetAccountStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Organization Admin Account
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetOrganizationAdminAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetOrganizationAdminAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the name of the delegated Amazon Web Services administrator account for a specified organization.
    /// </remarks>
    public Task<GetOrganizationAdminAccountResponse> GetOrganizationAdminAccount(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/account/organizationAdminAccount"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOrganizationAdminAccountResponse>(),
            GetOrganizationAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Organization Admin Account
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetOrganizationAdminAccountResponse"/> of <see cref="GetOrganizationAdminAccountError"/> instance.</returns>
    /// <remarks>
    /// Gets the name of the delegated Amazon Web Services administrator account for a specified organization.
    /// </remarks>
    public Task<ApiResult<GetOrganizationAdminAccountResponse, GetOrganizationAdminAccountError>> GetOrganizationAdminAccountAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/account/organizationAdminAccount"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetOrganizationAdminAccountResponse>(),
            GetOrganizationAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables Audit Manager for the specified Amazon Web Services account.
    /// </remarks>
    public Task<RegisterAccountResponse> RegisterAccount(RegisterAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/account/registerAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterAccountResponse>(),
            RegisterAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterAccountResponse"/> of <see cref="RegisterAccountError"/> instance.</returns>
    /// <remarks>
    /// Enables Audit Manager for the specified Amazon Web Services account.
    /// </remarks>
    public Task<ApiResult<RegisterAccountResponse, RegisterAccountError>> RegisterAccountAsResult(RegisterAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/account/registerAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterAccountResponse>(),
            RegisterAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Organization Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RegisterOrganizationAdminAccountResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RegisterOrganizationAdminAccountError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Enables an Amazon Web Services account within the organization as the delegated administrator for Audit Manager.
    /// </remarks>
    public Task<RegisterOrganizationAdminAccountResponse> RegisterOrganizationAdminAccount(RegisterOrganizationAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/account/registerOrganizationAdminAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterOrganizationAdminAccountResponse>(),
            RegisterOrganizationAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Register Organization Admin Account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RegisterOrganizationAdminAccountResponse"/> of <see cref="RegisterOrganizationAdminAccountError"/> instance.</returns>
    /// <remarks>
    /// Enables an Amazon Web Services account within the organization as the delegated administrator for Audit Manager.
    /// </remarks>
    public Task<ApiResult<RegisterOrganizationAdminAccountResponse, RegisterOrganizationAdminAccountError>> RegisterOrganizationAdminAccountAsResult(RegisterOrganizationAdminAccountRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/account/registerOrganizationAdminAccount"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RegisterOrganizationAdminAccountResponse>(),
            RegisterOrganizationAdminAccountError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
