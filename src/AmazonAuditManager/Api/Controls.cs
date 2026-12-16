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
using AmazonAuditManager.Requests.Controls;

namespace AmazonAuditManager.Api;

public sealed class Controls
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Controls(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateControlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateControlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a new custom control in Audit Manager.
    /// </remarks>
    public Task<CreateControlResponse> CreateControl(CreateControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/controls"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateControlResponse>(),
            CreateControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateControlResponse"/> of <see cref="CreateControlError"/> instance.</returns>
    /// <remarks>
    /// Creates a new custom control in Audit Manager.
    /// </remarks>
    public Task<ApiResult<CreateControlResponse, CreateControlError>> CreateControlAsResult(CreateControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/controls"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateControlResponse>(),
            CreateControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteControlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a custom control in Audit Manager. When you invoke this operation, the custom control is deleted from any frameworks or assessments that it’s currently part of. As a result, Audit Manager will stop collecting evidence for that custom control in all of your assessments. This includes assessments that you previously created before you deleted the custom control.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteControl(DeleteControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/controls/{controlId}"),
            [new TemplateParam("controlId", request.ControlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteControlError"/> instance.</returns>
    /// <remarks>
    /// Deletes a custom control in Audit Manager. When you invoke this operation, the custom control is deleted from any frameworks or assessments that it’s currently part of. As a result, Audit Manager will stop collecting evidence for that custom control in all of your assessments. This includes assessments that you previously created before you deleted the custom control.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteControlError>> DeleteControlAsResult(DeleteControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/controls/{controlId}"),
            [new TemplateParam("controlId", request.ControlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetControlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetControlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a specified control.
    /// </remarks>
    public Task<GetControlResponse> GetControl(GetControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/controls/{controlId}"),
            [new TemplateParam("controlId", request.ControlId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetControlResponse>(),
            GetControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetControlResponse"/> of <see cref="GetControlError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a specified control.
    /// </remarks>
    public Task<ApiResult<GetControlResponse, GetControlError>> GetControlAsResult(GetControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/controls/{controlId}"),
            [new TemplateParam("controlId", request.ControlId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetControlResponse>(),
            GetControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Controls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListControlsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListControlsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of controls from Audit Manager.
    /// </remarks>
    public Task<ListControlsResponse> ListControls(ListControlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/controls"),
            [],
            [
                new Param("controlType", request.ControlType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("controlCatalogId", request.ControlCatalogId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlsResponse>(),
            ListControlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Controls
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListControlsResponse"/> of <see cref="ListControlsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of controls from Audit Manager.
    /// </remarks>
    public Task<ApiResult<ListControlsResponse, ListControlsError>> ListControlsAsResult(ListControlsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/controls"),
            [],
            [
                new Param("controlType", request.ControlType),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("controlCatalogId", request.ControlCatalogId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlsResponse>(),
            ListControlsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssessmentControlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssessmentControlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a control within an assessment in Audit Manager.
    /// </remarks>
    public Task<UpdateAssessmentControlResponse> UpdateAssessmentControl(UpdateAssessmentControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/controlSets/{controlSetId}/controls/{controlId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("controlId", request.ControlId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentControlResponse>(),
            UpdateAssessmentControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssessmentControlResponse"/> of <see cref="UpdateAssessmentControlError"/> instance.</returns>
    /// <remarks>
    /// Updates a control within an assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<UpdateAssessmentControlResponse, UpdateAssessmentControlError>> UpdateAssessmentControlAsResult(UpdateAssessmentControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/controlSets/{controlSetId}/controls/{controlId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("controlId", request.ControlId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentControlResponse>(),
            UpdateAssessmentControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateControlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateControlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a custom control in Audit Manager.
    /// </remarks>
    public Task<UpdateControlResponse> UpdateControl(UpdateControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/controls/{controlId}"),
            [new TemplateParam("controlId", request.ControlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateControlResponse>(),
            UpdateControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateControlResponse"/> of <see cref="UpdateControlError"/> instance.</returns>
    /// <remarks>
    /// Updates a custom control in Audit Manager.
    /// </remarks>
    public Task<ApiResult<UpdateControlResponse, UpdateControlError>> UpdateControlAsResult(UpdateControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/controls/{controlId}"),
            [new TemplateParam("controlId", request.ControlId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateControlResponse>(),
            UpdateControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
