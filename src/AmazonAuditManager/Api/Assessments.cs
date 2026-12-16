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
using AmazonAuditManager.Requests.Assessments;

namespace AmazonAuditManager.Api;

public sealed class Assessments
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Assessments(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an assessment in Audit Manager.
    /// </remarks>
    public Task<CreateAssessmentResponse> CreateAssessment(CreateAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssessmentResponse>(),
            CreateAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateAssessmentResponse"/> of <see cref="CreateAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Creates an assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<CreateAssessmentResponse, CreateAssessmentError>> CreateAssessmentAsResult(CreateAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateAssessmentResponse>(),
            CreateAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an assessment in Audit Manager.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteAssessment(DeleteAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Deletes an assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAssessmentError>> DeleteAssessmentAsResult(DeleteAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a specified assessment.
    /// </remarks>
    public Task<GetAssessmentResponse> GetAssessment(GetAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssessmentResponse>(),
            GetAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssessmentResponse"/> of <see cref="GetAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a specified assessment.
    /// </remarks>
    public Task<ApiResult<GetAssessmentResponse, GetAssessmentError>> GetAssessmentAsResult(GetAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssessmentResponse>(),
            GetAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssessmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssessmentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of current and past assessments from Audit Manager.
    /// </remarks>
    public Task<ListAssessmentsResponse> ListAssessments(ListAssessmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments"),
            [],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentsResponse>(),
            ListAssessmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssessmentsResponse"/> of <see cref="ListAssessmentsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of current and past assessments from Audit Manager.
    /// </remarks>
    public Task<ApiResult<ListAssessmentsResponse, ListAssessmentsError>> ListAssessmentsAsResult(ListAssessmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments"),
            [],
            [
                new Param("status", request.Status),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentsResponse>(),
            ListAssessmentsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Edits an Audit Manager assessment.
    /// </remarks>
    public Task<UpdateAssessmentResponse> UpdateAssessment(UpdateAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentResponse>(),
            UpdateAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssessmentResponse"/> of <see cref="UpdateAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Edits an Audit Manager assessment.
    /// </remarks>
    public Task<ApiResult<UpdateAssessmentResponse, UpdateAssessmentError>> UpdateAssessmentAsResult(UpdateAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentResponse>(),
            UpdateAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssessmentStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssessmentStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of an assessment in Audit Manager.
    /// </remarks>
    public Task<UpdateAssessmentStatusResponse> UpdateAssessmentStatus(UpdateAssessmentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/status"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentStatusResponse>(),
            UpdateAssessmentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssessmentStatusResponse"/> of <see cref="UpdateAssessmentStatusError"/> instance.</returns>
    /// <remarks>
    /// Updates the status of an assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<UpdateAssessmentStatusResponse, UpdateAssessmentStatusError>> UpdateAssessmentStatusAsResult(UpdateAssessmentStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/status"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentStatusResponse>(),
            UpdateAssessmentStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
