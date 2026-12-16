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
using AmazonAuditManager.Requests.EvidenceApi;

namespace AmazonAuditManager.Api;

public sealed class EvidenceApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EvidenceApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Batch Import Evidence To Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BatchImportEvidenceToAssessmentControlResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="BatchImportEvidenceToAssessmentControlApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Adds one or more pieces of evidence to a control in an Audit Manager assessment. You can import manual evidence from any S3 bucket by specifying the S3 URI of the object. You can also upload a file from your browser, or enter plain text in response to a risk assessment question. The following restrictions apply to this action: manualEvidence can be only one of the following: evidenceFileName, s3ResourcePath, or textResponse Maximum size of an individual evidence file: 100 MB Number of daily manual evidence uploads per control: 100 Supported file formats: See Supported file types for manual evidence in the Audit Manager User Guide For more information about Audit Manager service restrictions, see Quotas and restrictions for Audit Manager.
    /// </remarks>
    public Task<BatchImportEvidenceToAssessmentControlResponse> BatchImportEvidenceToAssessmentControl(BatchImportEvidenceToAssessmentControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/assessments/{assessmentId}/controlSets/{controlSetId}/controls/{controlId}/evidence"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("controlId", request.ControlId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchImportEvidenceToAssessmentControlResponse>(),
            BatchImportEvidenceToAssessmentControlApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Batch Import Evidence To Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BatchImportEvidenceToAssessmentControlResponse"/> of <see cref="BatchImportEvidenceToAssessmentControlApiError"/> instance.</returns>
    /// <remarks>
    /// Adds one or more pieces of evidence to a control in an Audit Manager assessment. You can import manual evidence from any S3 bucket by specifying the S3 URI of the object. You can also upload a file from your browser, or enter plain text in response to a risk assessment question. The following restrictions apply to this action: manualEvidence can be only one of the following: evidenceFileName, s3ResourcePath, or textResponse Maximum size of an individual evidence file: 100 MB Number of daily manual evidence uploads per control: 100 Supported file formats: See Supported file types for manual evidence in the Audit Manager User Guide For more information about Audit Manager service restrictions, see Quotas and restrictions for Audit Manager.
    /// </remarks>
    public Task<ApiResult<BatchImportEvidenceToAssessmentControlResponse, BatchImportEvidenceToAssessmentControlApiError>> BatchImportEvidenceToAssessmentControlAsResult(BatchImportEvidenceToAssessmentControlRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/assessments/{assessmentId}/controlSets/{controlSetId}/controls/{controlId}/evidence"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("controlId", request.ControlId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BatchImportEvidenceToAssessmentControlResponse>(),
            BatchImportEvidenceToAssessmentControlApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvidenceResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets information about a specified evidence item.
    /// </remarks>
    public Task<GetEvidenceResponse> GetEvidence(GetEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/assessments/{assessmentId}/controlSets/{controlSetId}/evidenceFolders/{evidenceFolderId}/evidence/{evidenceId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("evidenceFolderId", request.EvidenceFolderId),
                new TemplateParam("evidenceId", request.EvidenceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceResponse>(),
            GetEvidenceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceResponse"/> of <see cref="GetEvidenceError"/> instance.</returns>
    /// <remarks>
    /// Gets information about a specified evidence item.
    /// </remarks>
    public Task<ApiResult<GetEvidenceResponse, GetEvidenceError>> GetEvidenceAsResult(GetEvidenceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/assessments/{assessmentId}/controlSets/{controlSetId}/evidenceFolders/{evidenceFolderId}/evidence/{evidenceId}"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("evidenceFolderId", request.EvidenceFolderId),
                new TemplateParam("evidenceId", request.EvidenceId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceResponse>(),
            GetEvidenceError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence By Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEvidenceByEvidenceFolderResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceByEvidenceFolderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets all evidence from a specified evidence folder in Audit Manager.
    /// </remarks>
    public Task<GetEvidenceByEvidenceFolderResponse> GetEvidenceByEvidenceFolder(GetEvidenceByEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/assessments/{assessmentId}/controlSets/{controlSetId}/evidenceFolders/{evidenceFolderId}/evidence"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("evidenceFolderId", request.EvidenceFolderId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceByEvidenceFolderResponse>(),
            GetEvidenceByEvidenceFolderError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence By Evidence Folder
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceByEvidenceFolderResponse"/> of <see cref="GetEvidenceByEvidenceFolderError"/> instance.</returns>
    /// <remarks>
    /// Gets all evidence from a specified evidence folder in Audit Manager.
    /// </remarks>
    public Task<ApiResult<GetEvidenceByEvidenceFolderResponse, GetEvidenceByEvidenceFolderError>> GetEvidenceByEvidenceFolderAsResult(GetEvidenceByEvidenceFolderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/assessments/{assessmentId}/controlSets/{controlSetId}/evidenceFolders/{evidenceFolderId}/evidence"),
            [
                new TemplateParam("assessmentId", request.AssessmentId),
                new TemplateParam("controlSetId", request.ControlSetId),
                new TemplateParam("evidenceFolderId", request.EvidenceFolderId),
            ],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEvidenceByEvidenceFolderResponse>(),
            GetEvidenceByEvidenceFolderError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetEvidenceFoldersByAssessmentControlError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets a list of evidence folders that are associated with a specified control in an Audit Manager assessment.
    /// </remarks>
    public Task<GetEvidenceFoldersByAssessmentControlResponse> GetEvidenceFoldersByAssessmentControl(GetEvidenceFoldersByAssessmentControlRequest request,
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
            GetEvidenceFoldersByAssessmentControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Evidence Folders By Assessment Control
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEvidenceFoldersByAssessmentControlResponse"/> of <see cref="GetEvidenceFoldersByAssessmentControlError"/> instance.</returns>
    /// <remarks>
    /// Gets a list of evidence folders that are associated with a specified control in an Audit Manager assessment.
    /// </remarks>
    public Task<ApiResult<GetEvidenceFoldersByAssessmentControlResponse, GetEvidenceFoldersByAssessmentControlError>> GetEvidenceFoldersByAssessmentControlAsResult(GetEvidenceFoldersByAssessmentControlRequest request,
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
            GetEvidenceFoldersByAssessmentControlError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
