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
using AmazonAuditManager.Requests.Assessmentframeworksharerequests;

namespace AmazonAuditManager.Api;

public sealed class Assessmentframeworksharerequests
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Assessmentframeworksharerequests(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Assessment Framework Share
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssessmentFrameworkShareError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a share request for a custom framework in Audit Manager.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAssessmentFrameworkShare(DeleteAssessmentFrameworkShareRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworkShareRequests/{requestId}"),
            [new TemplateParam("requestId", request.RequestId)],
            [new Param("requestType", request.RequestType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAssessmentFrameworkShareError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Assessment Framework Share
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteAssessmentFrameworkShareError"/> instance.</returns>
    /// <remarks>
    /// Deletes a share request for a custom framework in Audit Manager.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentFrameworkShareError>> DeleteAssessmentFrameworkShareAsResult(DeleteAssessmentFrameworkShareRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworkShareRequests/{requestId}"),
            [new TemplateParam("requestId", request.RequestId)],
            [new Param("requestType", request.RequestType)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAssessmentFrameworkShareError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessment Framework Share Requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssessmentFrameworkShareRequestsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssessmentFrameworkShareRequestsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of sent or received share requests for custom frameworks in Audit Manager.
    /// </remarks>
    public Task<ListAssessmentFrameworkShareRequestsResponse> ListAssessmentFrameworkShareRequests(ListAssessmentFrameworkShareRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworkShareRequests"),
            [],
            [
                new Param("requestType", request.RequestType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentFrameworkShareRequestsResponse>(),
            ListAssessmentFrameworkShareRequestsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessment Framework Share Requests
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssessmentFrameworkShareRequestsResponse"/> of <see cref="ListAssessmentFrameworkShareRequestsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of sent or received share requests for custom frameworks in Audit Manager.
    /// </remarks>
    public Task<ApiResult<ListAssessmentFrameworkShareRequestsResponse, ListAssessmentFrameworkShareRequestsError>> ListAssessmentFrameworkShareRequestsAsResult(ListAssessmentFrameworkShareRequestsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworkShareRequests"),
            [],
            [
                new Param("requestType", request.RequestType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentFrameworkShareRequestsResponse>(),
            ListAssessmentFrameworkShareRequestsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Framework Share
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssessmentFrameworkShareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssessmentFrameworkShareError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a share request for a custom framework in Audit Manager.
    /// </remarks>
    public Task<UpdateAssessmentFrameworkShareResponse> UpdateAssessmentFrameworkShare(UpdateAssessmentFrameworkShareRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworkShareRequests/{requestId}"),
            [new TemplateParam("requestId", request.RequestId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentFrameworkShareResponse>(),
            UpdateAssessmentFrameworkShareError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Framework Share
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssessmentFrameworkShareResponse"/> of <see cref="UpdateAssessmentFrameworkShareError"/> instance.</returns>
    /// <remarks>
    /// Updates a share request for a custom framework in Audit Manager.
    /// </remarks>
    public Task<ApiResult<UpdateAssessmentFrameworkShareResponse, UpdateAssessmentFrameworkShareError>> UpdateAssessmentFrameworkShareAsResult(UpdateAssessmentFrameworkShareRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworkShareRequests/{requestId}"),
            [new TemplateParam("requestId", request.RequestId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentFrameworkShareResponse>(),
            UpdateAssessmentFrameworkShareError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
