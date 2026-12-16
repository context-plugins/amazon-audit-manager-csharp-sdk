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
using AmazonAuditManager.Requests.Operations;

namespace AmazonAuditManager.Api;

public sealed class Operations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Operations(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Associate Assessment Report Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AssociateAssessmentReportEvidenceFolderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates an evidence folder to an assessment report in an Audit Manager assessment.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> AssociateAssessmentReportEvidenceFolder(AssociateAssessmentReportEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/associateToAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateAssessmentReportEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate Assessment Report Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="AssociateAssessmentReportEvidenceFolderError"/> instance.</returns>
    /// <remarks>
    /// Associates an evidence folder to an assessment report in an Audit Manager assessment.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateAssessmentReportEvidenceFolderError>> AssociateAssessmentReportEvidenceFolderAsResult(AssociateAssessmentReportEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/associateToAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AssociateAssessmentReportEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Assessment Report Evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchAssociateAssessmentReportEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchAssociateAssessmentReportEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Associates a list of evidence to an assessment report in an Audit Manager assessment.
    /// </remarks>
    public Task<BatchAssociateAssessmentReportEvidenceResponse> BatchAssociateAssessmentReportEvidence(BatchAssociateAssessmentReportEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/batchAssociateToAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateAssessmentReportEvidenceResponse>(),
            BatchAssociateAssessmentReportEvidenceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Associate Assessment Report Evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchAssociateAssessmentReportEvidenceResponse"/> of <see cref="BatchAssociateAssessmentReportEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Associates a list of evidence to an assessment report in an Audit Manager assessment.
    /// </remarks>
    public Task<ApiResult<BatchAssociateAssessmentReportEvidenceResponse, BatchAssociateAssessmentReportEvidenceError>> BatchAssociateAssessmentReportEvidenceAsResult(BatchAssociateAssessmentReportEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/batchAssociateToAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchAssociateAssessmentReportEvidenceResponse>(),
            BatchAssociateAssessmentReportEvidenceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Assessment Report Evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchDisassociateAssessmentReportEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchDisassociateAssessmentReportEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates a list of evidence from an assessment report in Audit Manager.
    /// </remarks>
    public Task<BatchDisassociateAssessmentReportEvidenceResponse> BatchDisassociateAssessmentReportEvidence(BatchDisassociateAssessmentReportEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/batchDisassociateFromAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateAssessmentReportEvidenceResponse>(),
            BatchDisassociateAssessmentReportEvidenceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Disassociate Assessment Report Evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchDisassociateAssessmentReportEvidenceResponse"/> of <see cref="BatchDisassociateAssessmentReportEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Disassociates a list of evidence from an assessment report in Audit Manager.
    /// </remarks>
    public Task<ApiResult<BatchDisassociateAssessmentReportEvidenceResponse, BatchDisassociateAssessmentReportEvidenceError>> BatchDisassociateAssessmentReportEvidenceAsResult(BatchDisassociateAssessmentReportEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/batchDisassociateFromAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchDisassociateAssessmentReportEvidenceResponse>(),
            BatchDisassociateAssessmentReportEvidenceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Assessment Report Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DisassociateAssessmentReportEvidenceFolderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Disassociates an evidence folder from the specified assessment report in Audit Manager.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DisassociateAssessmentReportEvidenceFolder(DisassociateAssessmentReportEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/disassociateFromAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAssessmentReportEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate Assessment Report Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DisassociateAssessmentReportEvidenceFolderError"/> instance.</returns>
    /// <remarks>
    /// Disassociates an evidence folder from the specified assessment report in Audit Manager.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateAssessmentReportEvidenceFolderError>> DisassociateAssessmentReportEvidenceFolderAsResult(DisassociateAssessmentReportEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/disassociateFromAssessmentReport"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DisassociateAssessmentReportEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Assessment Report Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssessmentReportUrlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssessmentReportUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the URL of an assessment report in Audit Manager.
    /// </remarks>
    public Task<GetAssessmentReportUrlResponse> GetAssessmentReportUrl(GetAssessmentReportUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/reports/{assessmentReportId}/url"),
            [
                new TemplateParam("assessmentReportId", request.AssessmentReportId),
                new TemplateParam("assessmentId", request.AssessmentId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssessmentReportUrlResponse>(),
            GetAssessmentReportUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Assessment Report Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssessmentReportUrlResponse"/> of <see cref="GetAssessmentReportUrlError"/> instance.</returns>
    /// <remarks>
    /// Gets the URL of an assessment report in Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetAssessmentReportUrlResponse, GetAssessmentReportUrlError>> GetAssessmentReportUrlAsResult(GetAssessmentReportUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/reports/{assessmentReportId}/url"),
            [
                new TemplateParam("assessmentReportId", request.AssessmentReportId),
                new TemplateParam("assessmentId", request.AssessmentId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssessmentReportUrlResponse>(),
            GetAssessmentReportUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Change Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetChangeLogsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetChangeLogsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of changelogs from Audit Manager.
    /// </remarks>
    public Task<GetChangeLogsResponse> GetChangeLogs(GetChangeLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/changelogs"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [
                new Param("controlSetId", request.ControlSetId),
                new Param("controlId", request.ControlId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetChangeLogsResponse>(),
            GetChangeLogsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Change Logs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetChangeLogsResponse"/> of <see cref="GetChangeLogsError"/> instance.</returns>
    /// <remarks>
    /// Gets a list of changelogs from Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetChangeLogsResponse, GetChangeLogsError>> GetChangeLogsAsResult(GetChangeLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/changelogs"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [
                new Param("controlSetId", request.ControlSetId),
                new Param("controlId", request.ControlId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetChangeLogsResponse>(),
            GetChangeLogsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence File Upload Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvidenceFileUploadUrlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceFileUploadUrlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a presigned Amazon S3 URL that can be used to upload a file as manual evidence. For instructions on how to use this operation, see Upload a file from your browser in the Audit Manager User Guide. The following restrictions apply to this operation: Maximum size of an individual evidence file: 100 MB Number of daily manual evidence uploads per control: 100 Supported file formats: See Supported file types for manual evidence in the Audit Manager User Guide For more information about Audit Manager service restrictions, see Quotas and restrictions for Audit Manager.
    /// </remarks>
    public Task<GetEvidenceFileUploadUrlResponse> GetEvidenceFileUploadUrl(GetEvidenceFileUploadUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/evidenceFileUploadUrl"),
            [],
            [new Param("fileName", request.FileName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFileUploadUrlResponse>(),
            GetEvidenceFileUploadUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence File Upload Url
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceFileUploadUrlResponse"/> of <see cref="GetEvidenceFileUploadUrlError"/> instance.</returns>
    /// <remarks>
    /// Creates a presigned Amazon S3 URL that can be used to upload a file as manual evidence. For instructions on how to use this operation, see Upload a file from your browser in the Audit Manager User Guide. The following restrictions apply to this operation: Maximum size of an individual evidence file: 100 MB Number of daily manual evidence uploads per control: 100 Supported file formats: See Supported file types for manual evidence in the Audit Manager User Guide For more information about Audit Manager service restrictions, see Quotas and restrictions for Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetEvidenceFileUploadUrlResponse, GetEvidenceFileUploadUrlError>> GetEvidenceFileUploadUrlAsResult(GetEvidenceFileUploadUrlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/evidenceFileUploadUrl"),
            [],
            [new Param("fileName", request.FileName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFileUploadUrlResponse>(),
            GetEvidenceFileUploadUrlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvidenceFolderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceFolderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets an evidence folder from a specified assessment in Audit Manager.
    /// </remarks>
    public Task<GetEvidenceFolderResponse> GetEvidenceFolder(GetEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/assessments/{assessmentId}/controlSets/{controlSetId}/evidenceFolders/{evidenceFolderId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("evidenceFolderId", request.EvidenceFolderId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFolderResponse>(),
            GetEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceFolderResponse"/> of <see cref="GetEvidenceFolderError"/> instance.</returns>
    /// <remarks>
    /// Gets an evidence folder from a specified assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetEvidenceFolderResponse, GetEvidenceFolderError>> GetEvidenceFolderAsResult(GetEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/assessments/{assessmentId}/controlSets/{controlSetId}/evidenceFolders/{evidenceFolderId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("evidenceFolderId", request.EvidenceFolderId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFolderResponse>(),
            GetEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folders By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvidenceFoldersByAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceFoldersByAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the evidence folders from a specified assessment in Audit Manager.
    /// </remarks>
    public Task<GetEvidenceFoldersByAssessmentResponse> GetEvidenceFoldersByAssessment(GetEvidenceFoldersByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/evidenceFolders"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFoldersByAssessmentResponse>(),
            GetEvidenceFoldersByAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folders By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceFoldersByAssessmentResponse"/> of <see cref="GetEvidenceFoldersByAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Gets the evidence folders from a specified assessment in Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetEvidenceFoldersByAssessmentResponse, GetEvidenceFoldersByAssessmentError>> GetEvidenceFoldersByAssessmentAsResult(GetEvidenceFoldersByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/evidenceFolders"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFoldersByAssessmentResponse>(),
            GetEvidenceFoldersByAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folders By Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvidenceFoldersByAssessmentControlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceFoldersByAssessmentControl2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of evidence folders that are associated with a specified control in an Audit Manager assessment.
    /// </remarks>
    public Task<GetEvidenceFoldersByAssessmentControlResponse> GetEvidenceFoldersByAssessmentControl2(GetEvidenceFoldersByAssessmentControl2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/assessments/{assessmentId}/evidenceFolders-by-assessment-control/{controlSetId}/{controlId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("controlId", request.ControlId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFoldersByAssessmentControlResponse>(),
            GetEvidenceFoldersByAssessmentControl2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folders By Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceFoldersByAssessmentControlResponse"/> of <see cref="GetEvidenceFoldersByAssessmentControl2Error"/> instance.</returns>
    /// <remarks>
    /// Gets a list of evidence folders that are associated with a specified control in an Audit Manager assessment.
    /// </remarks>
    public Task<ApiResult<GetEvidenceFoldersByAssessmentControlResponse, GetEvidenceFoldersByAssessmentControl2Error>> GetEvidenceFoldersByAssessmentControl2AsResult(GetEvidenceFoldersByAssessmentControl2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/assessments/{assessmentId}/evidenceFolders-by-assessment-control/{controlSetId}/{controlId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("controlId", request.ControlId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceFoldersByAssessmentControlResponse>(),
            GetEvidenceFoldersByAssessmentControl2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Services In Scope
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetServicesInScopeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServicesInScopeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of the Amazon Web Services services from which Audit Manager can collect evidence. Audit Manager defines which Amazon Web Services services are in scope for an assessment. Audit Manager infers this scope by examining the assessment’s controls and their data sources, and then mapping this information to one or more of the corresponding Amazon Web Services services that are in this list. For information about why it's no longer possible to specify services in scope manually, see I can't edit the services in scope for my assessment in the Troubleshooting section of the Audit Manager user guide.
    /// </remarks>
    public Task<GetServicesInScopeResponse> GetServicesInScope(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/services"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServicesInScopeResponse>(),
            GetServicesInScopeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Services In Scope
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetServicesInScopeResponse"/> of <see cref="GetServicesInScopeError"/> instance.</returns>
    /// <remarks>
    /// Gets a list of the Amazon Web Services services from which Audit Manager can collect evidence. Audit Manager defines which Amazon Web Services services are in scope for an assessment. Audit Manager infers this scope by examining the assessment’s controls and their data sources, and then mapping this information to one or more of the corresponding Amazon Web Services services that are in this list. For information about why it's no longer possible to specify services in scope manually, see I can't edit the services in scope for my assessment in the Troubleshooting section of the Audit Manager user guide.
    /// </remarks>
    public Task<ApiResult<GetServicesInScopeResponse, GetServicesInScopeError>> GetServicesInScopeAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/services"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetServicesInScopeResponse>(),
            GetServicesInScopeError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Keywords For Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListKeywordsForDataSourceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListKeywordsForDataSourceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of keywords that are pre-mapped to the specified control data source.
    /// </remarks>
    public Task<ListKeywordsForDataSourceResponse> ListKeywordsForDataSource(ListKeywordsForDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/dataSourceKeywords"),
            [],
            [
                new Param("source", request.Source),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListKeywordsForDataSourceResponse>(),
            ListKeywordsForDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Keywords For Data Source
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListKeywordsForDataSourceResponse"/> of <see cref="ListKeywordsForDataSourceError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of keywords that are pre-mapped to the specified control data source.
    /// </remarks>
    public Task<ApiResult<ListKeywordsForDataSourceResponse, ListKeywordsForDataSourceError>> ListKeywordsForDataSourceAsResult(ListKeywordsForDataSourceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/dataSourceKeywords"),
            [],
            [
                new Param("source", request.Source),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListKeywordsForDataSourceResponse>(),
            ListKeywordsForDataSourceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListNotificationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListNotificationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list of all Audit Manager notifications.
    /// </remarks>
    public Task<ListNotificationsResponse> ListNotifications(ListNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/notifications"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNotificationsResponse>(),
            ListNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Notifications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListNotificationsResponse"/> of <see cref="ListNotificationsError"/> instance.</returns>
    /// <remarks>
    /// Returns a list of all Audit Manager notifications.
    /// </remarks>
    public Task<ApiResult<ListNotificationsResponse, ListNotificationsError>> ListNotificationsAsResult(ListNotificationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/notifications"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListNotificationsResponse>(),
            ListNotificationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Assessment Framework Share
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartAssessmentFrameworkShareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartAssessmentFrameworkShareError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a share request for a custom framework in Audit Manager. The share request specifies a recipient and notifies them that a custom framework is available. Recipients have 120 days to accept or decline the request. If no action is taken, the share request expires. When you create a share request, Audit Manager stores a snapshot of your custom framework in the US East (N. Virginia) Amazon Web Services Region. Audit Manager also stores a backup of the same snapshot in the US West (Oregon) Amazon Web Services Region. Audit Manager deletes the snapshot and the backup snapshot when one of the following events occurs: The sender revokes the share request. The recipient declines the share request. The recipient encounters an error and doesn't successfully accept the share request. The share request expires before the recipient responds to the request. When a sender resends a share request, the snapshot is replaced with an updated version that corresponds with the latest version of the custom framework. When a recipient accepts a share request, the snapshot is replicated into their Amazon Web Services account under the Amazon Web Services Region that was specified in the share request
    /// </remarks>
    public Task<StartAssessmentFrameworkShareResponse> StartAssessmentFrameworkShare(StartAssessmentFrameworkShareRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentFrameworks/{frameworkId}/shareRequests"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAssessmentFrameworkShareResponse>(),
            StartAssessmentFrameworkShareError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Assessment Framework Share
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartAssessmentFrameworkShareResponse"/> of <see cref="StartAssessmentFrameworkShareError"/> instance.</returns>
    /// <remarks>
    /// Creates a share request for a custom framework in Audit Manager. The share request specifies a recipient and notifies them that a custom framework is available. Recipients have 120 days to accept or decline the request. If no action is taken, the share request expires. When you create a share request, Audit Manager stores a snapshot of your custom framework in the US East (N. Virginia) Amazon Web Services Region. Audit Manager also stores a backup of the same snapshot in the US West (Oregon) Amazon Web Services Region. Audit Manager deletes the snapshot and the backup snapshot when one of the following events occurs: The sender revokes the share request. The recipient declines the share request. The recipient encounters an error and doesn't successfully accept the share request. The share request expires before the recipient responds to the request. When a sender resends a share request, the snapshot is replaced with an updated version that corresponds with the latest version of the custom framework. When a recipient accepts a share request, the snapshot is replicated into their Amazon Web Services account under the Amazon Web Services Region that was specified in the share request
    /// </remarks>
    public Task<ApiResult<StartAssessmentFrameworkShareResponse, StartAssessmentFrameworkShareError>> StartAssessmentFrameworkShareAsResult(StartAssessmentFrameworkShareRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentFrameworks/{frameworkId}/shareRequests"),
            [new TemplateParam("frameworkId", request.FrameworkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartAssessmentFrameworkShareResponse>(),
            StartAssessmentFrameworkShareError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Control Set Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssessmentControlSetStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssessmentControlSetStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the status of a control set in an Audit Manager assessment.
    /// </remarks>
    public Task<UpdateAssessmentControlSetStatusResponse> UpdateAssessmentControlSetStatus(UpdateAssessmentControlSetStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/controlSets/{controlSetId}/status"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentControlSetStatusResponse>(),
            UpdateAssessmentControlSetStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Assessment Control Set Status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssessmentControlSetStatusResponse"/> of <see cref="UpdateAssessmentControlSetStatusError"/> instance.</returns>
    /// <remarks>
    /// Updates the status of a control set in an Audit Manager assessment.
    /// </remarks>
    public Task<ApiResult<UpdateAssessmentControlSetStatusResponse, UpdateAssessmentControlSetStatusError>> UpdateAssessmentControlSetStatusAsResult(UpdateAssessmentControlSetStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/controlSets/{controlSetId}/status"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssessmentControlSetStatusResponse>(),
            UpdateAssessmentControlSetStatusError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Validate Assessment Report Integrity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ValidateAssessmentReportIntegrityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ValidateAssessmentReportIntegrityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Validates the integrity of an assessment report in Audit Manager.
    /// </remarks>
    public Task<ValidateAssessmentReportIntegrityResponse> ValidateAssessmentReportIntegrity(ValidateAssessmentReportIntegrityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessmentReports/integrity"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ValidateAssessmentReportIntegrityResponse>(),
            ValidateAssessmentReportIntegrityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Validate Assessment Report Integrity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ValidateAssessmentReportIntegrityResponse"/> of <see cref="ValidateAssessmentReportIntegrityError"/> instance.</returns>
    /// <remarks>
    /// Validates the integrity of an assessment report in Audit Manager.
    /// </remarks>
    public Task<ApiResult<ValidateAssessmentReportIntegrityResponse, ValidateAssessmentReportIntegrityError>> ValidateAssessmentReportIntegrityAsResult(ValidateAssessmentReportIntegrityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessmentReports/integrity"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ValidateAssessmentReportIntegrityResponse>(),
            ValidateAssessmentReportIntegrityError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
