using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAuditManager.Core;
using AmazonAuditManager.Core.Exceptions;
using AmazonAuditManager.Core.Models;
using AmazonAuditManager.Core.Request;
using AmazonAuditManager.Core.Response;
using AmazonAuditManager.Errors;
using AmazonAuditManager.Models;
using AmazonAuditManager.Requests.Delegations;

namespace AmazonAuditManager.Api;

public sealed class Delegations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Delegations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Create Delegation By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchCreateDelegationByAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchCreateDelegationByAssessmentApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a batch of delegations for an assessment in Audit Manager.
    /// </remarks>
    public Task<BatchCreateDelegationByAssessmentResponse> BatchCreateDelegationByAssessment(BatchCreateDelegationByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/delegations"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchCreateDelegationByAssessmentResponse>(),
            BatchCreateDelegationByAssessmentApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Create Delegation By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchCreateDelegationByAssessmentResponse"/> of <see cref="BatchCreateDelegationByAssessmentApiError"/> instance.</returns>
    /// <remarks>
    /// Creates a batch of delegations for an assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<BatchCreateDelegationByAssessmentResponse, BatchCreateDelegationByAssessmentApiError>> BatchCreateDelegationByAssessmentAsResult(BatchCreateDelegationByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/delegations"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchCreateDelegationByAssessmentResponse>(),
            BatchCreateDelegationByAssessmentApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Delegation By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDeleteDelegationByAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDeleteDelegationByAssessmentApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a batch of delegations for an assessment in Audit Manager.
    /// </remarks>
    public Task<BatchDeleteDelegationByAssessmentResponse> BatchDeleteDelegationByAssessment(BatchDeleteDelegationByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/delegations"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteDelegationByAssessmentResponse>(),
            BatchDeleteDelegationByAssessmentApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Delete Delegation By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDeleteDelegationByAssessmentResponse"/> of <see cref="BatchDeleteDelegationByAssessmentApiError"/> instance.</returns>
    /// <remarks>
    /// Deletes a batch of delegations for an assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<BatchDeleteDelegationByAssessmentResponse, BatchDeleteDelegationByAssessmentApiError>> BatchDeleteDelegationByAssessmentAsResult(BatchDeleteDelegationByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/delegations"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDeleteDelegationByAssessmentResponse>(),
            BatchDeleteDelegationByAssessmentApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Delegations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDelegationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDelegationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of delegations from an audit owner to a delegate.
    /// </remarks>
    public Task<GetDelegationsResponse> GetDelegations(GetDelegationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/delegations"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDelegationsResponse>(),
            GetDelegationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Delegations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDelegationsResponse"/> of <see cref="GetDelegationsError"/> instance.</returns>
    /// <remarks>
    /// Gets a list of delegations from an audit owner to a delegate.
    /// </remarks>
    public Task<ApiResult<GetDelegationsResponse, GetDelegationsError>> GetDelegationsAsResult(GetDelegationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/delegations"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDelegationsResponse>(),
            GetDelegationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
