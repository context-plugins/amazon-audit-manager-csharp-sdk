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
using AmazonAuditManager.Requests.Frameworks;

namespace AmazonAuditManager.Api;

public sealed class Frameworks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Frameworks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAssessmentFrameworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAssessmentFrameworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a custom framework in Audit Manager.
    /// </remarks>
    public Task<CreateAssessmentFrameworkResponse> CreateAssessmentFramework(CreateAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssessmentFrameworkResponse>(),
            CreateAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAssessmentFrameworkResponse"/> of <see cref="CreateAssessmentFrameworkError"/> instance.</returns>
    /// <remarks>
    /// Creates a custom framework in Audit Manager.
    /// </remarks>
    public Task<ApiResult<CreateAssessmentFrameworkResponse, CreateAssessmentFrameworkError>> CreateAssessmentFrameworkAsResult(CreateAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssessmentFrameworkResponse>(),
            CreateAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssessmentFrameworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom framework in Audit Manager.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAssessmentFramework(DeleteAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworks/{frameworkId}"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteAssessmentFrameworkError"/> instance.</returns>
    /// <remarks>
    /// Deletes a custom framework in Audit Manager.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentFrameworkError>> DeleteAssessmentFrameworkAsResult(DeleteAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworks/{frameworkId}"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssessmentFrameworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssessmentFrameworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a specified framework.
    /// </remarks>
    public Task<GetAssessmentFrameworkResponse> GetAssessmentFramework(GetAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworks/{frameworkId}"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssessmentFrameworkResponse>(),
            GetAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssessmentFrameworkResponse"/> of <see cref="GetAssessmentFrameworkError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a specified framework.
    /// </remarks>
    public Task<ApiResult<GetAssessmentFrameworkResponse, GetAssessmentFrameworkError>> GetAssessmentFrameworkAsResult(GetAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworks/{frameworkId}"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssessmentFrameworkResponse>(),
            GetAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessment Frameworks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssessmentFrameworksResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssessmentFrameworksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of the frameworks that are available in the Audit Manager framework library.
    /// </remarks>
    public Task<ListAssessmentFrameworksResponse> ListAssessmentFrameworks(ListAssessmentFrameworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworks"),
            [],
            [
                new Param("frameworkType", request.FrameworkType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentFrameworksResponse>(),
            ListAssessmentFrameworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessment Frameworks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssessmentFrameworksResponse"/> of <see cref="ListAssessmentFrameworksError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of the frameworks that are available in the Audit Manager framework library.
    /// </remarks>
    public Task<ApiResult<ListAssessmentFrameworksResponse, ListAssessmentFrameworksError>> ListAssessmentFrameworksAsResult(ListAssessmentFrameworksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworks"),
            [],
            [
                new Param("frameworkType", request.FrameworkType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentFrameworksResponse>(),
            ListAssessmentFrameworksError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssessmentFrameworkResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssessmentFrameworkError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a custom framework in Audit Manager.
    /// </remarks>
    public Task<UpdateAssessmentFrameworkResponse> UpdateAssessmentFramework(UpdateAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworks/{frameworkId}"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentFrameworkResponse>(),
            UpdateAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Framework
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssessmentFrameworkResponse"/> of <see cref="UpdateAssessmentFrameworkError"/> instance.</returns>
    /// <remarks>
    /// Updates a custom framework in Audit Manager.
    /// </remarks>
    public Task<ApiResult<UpdateAssessmentFrameworkResponse, UpdateAssessmentFrameworkError>> UpdateAssessmentFrameworkAsResult(UpdateAssessmentFrameworkRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworks/{frameworkId}"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentFrameworkResponse>(),
            UpdateAssessmentFrameworkError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
