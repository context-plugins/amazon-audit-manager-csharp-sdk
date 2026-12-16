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
using AmazonAuditManager.Requests.InsightsApi;

namespace AmazonAuditManager.Api;

public sealed class InsightsApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal InsightsApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Insights
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInsightsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInsightsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the latest analytics data for all your current active assessments.
    /// </remarks>
    public Task<GetInsightsResponse> GetInsights(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/insights"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInsightsResponse>(),
            GetInsightsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Insights
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInsightsResponse"/> of <see cref="GetInsightsError"/> instance.</returns>
    /// <remarks>
    /// Gets the latest analytics data for all your current active assessments.
    /// </remarks>
    public Task<ApiResult<GetInsightsResponse, GetInsightsError>> GetInsightsAsResult(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/insights"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInsightsResponse>(),
            GetInsightsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Insights By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetInsightsByAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetInsightsByAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the latest analytics data for a specific active assessment.
    /// </remarks>
    public Task<GetInsightsByAssessmentResponse> GetInsightsByAssessment(GetInsightsByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/insights/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInsightsByAssessmentResponse>(),
            GetInsightsByAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Insights By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetInsightsByAssessmentResponse"/> of <see cref="GetInsightsByAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Gets the latest analytics data for a specific active assessment.
    /// </remarks>
    public Task<ApiResult<GetInsightsByAssessmentResponse, GetInsightsByAssessmentError>> GetInsightsByAssessmentAsResult(GetInsightsByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/insights/assessments/{assessmentId}"),
            [new TemplateParam("assessmentId", request.AssessmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetInsightsByAssessmentResponse>(),
            GetInsightsByAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessment Control Insights By Control Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListAssessmentControlInsightsByControlDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAssessmentControlInsightsByControlDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the latest analytics data for controls within a specific control domain and a specific active assessment. Control insights are listed only if the control belongs to the control domain and assessment that was specified. Moreover, the control must have collected evidence on the lastUpdated date of controlInsightsByAssessment. If neither of these conditions are met, no data is listed for that control.
    /// </remarks>
    public Task<ListAssessmentControlInsightsByControlDomainResponse> ListAssessmentControlInsightsByControlDomain(ListAssessmentControlInsightsByControlDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/insights/controls-by-assessment"),
            [],
            [
                new Param("controlDomainId", request.ControlDomainId),
                new Param("assessmentId", request.AssessmentId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentControlInsightsByControlDomainResponse>(),
            ListAssessmentControlInsightsByControlDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Assessment Control Insights By Control Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListAssessmentControlInsightsByControlDomainResponse"/> of <see cref="ListAssessmentControlInsightsByControlDomainError"/> instance.</returns>
    /// <remarks>
    /// Lists the latest analytics data for controls within a specific control domain and a specific active assessment. Control insights are listed only if the control belongs to the control domain and assessment that was specified. Moreover, the control must have collected evidence on the lastUpdated date of controlInsightsByAssessment. If neither of these conditions are met, no data is listed for that control.
    /// </remarks>
    public Task<ApiResult<ListAssessmentControlInsightsByControlDomainResponse, ListAssessmentControlInsightsByControlDomainError>> ListAssessmentControlInsightsByControlDomainAsResult(ListAssessmentControlInsightsByControlDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/insights/controls-by-assessment"),
            [],
            [
                new Param("controlDomainId", request.ControlDomainId),
                new Param("assessmentId", request.AssessmentId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListAssessmentControlInsightsByControlDomainResponse>(),
            ListAssessmentControlInsightsByControlDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Control Domain Insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListControlDomainInsightsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListControlDomainInsightsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the latest analytics data for control domains across all of your active assessments. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference. A control domain is listed only if at least one of the controls within that domain collected evidence on the lastUpdated date of controlDomainInsights. If this condition isn’t met, no data is listed for that control domain.
    /// </remarks>
    public Task<ListControlDomainInsightsResponse> ListControlDomainInsights(ListControlDomainInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/insights/control-domains"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlDomainInsightsResponse>(),
            ListControlDomainInsightsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Control Domain Insights
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListControlDomainInsightsResponse"/> of <see cref="ListControlDomainInsightsError"/> instance.</returns>
    /// <remarks>
    /// Lists the latest analytics data for control domains across all of your active assessments. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference. A control domain is listed only if at least one of the controls within that domain collected evidence on the lastUpdated date of controlDomainInsights. If this condition isn’t met, no data is listed for that control domain.
    /// </remarks>
    public Task<ApiResult<ListControlDomainInsightsResponse, ListControlDomainInsightsError>> ListControlDomainInsightsAsResult(ListControlDomainInsightsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/insights/control-domains"),
            [],
            [new Param("nextToken", request.NextToken), new Param("maxResults", request.MaxResults)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlDomainInsightsResponse>(),
            ListControlDomainInsightsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Control Domain Insights By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListControlDomainInsightsByAssessmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListControlDomainInsightsByAssessmentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists analytics data for control domains within a specified active assessment. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference. A control domain is listed only if at least one of the controls within that domain collected evidence on the lastUpdated date of controlDomainInsights. If this condition isn’t met, no data is listed for that domain.
    /// </remarks>
    public Task<ListControlDomainInsightsByAssessmentResponse> ListControlDomainInsightsByAssessment(ListControlDomainInsightsByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/insights/control-domains-by-assessment"),
            [],
            [
                new Param("assessmentId", request.AssessmentId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlDomainInsightsByAssessmentResponse>(),
            ListControlDomainInsightsByAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Control Domain Insights By Assessment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListControlDomainInsightsByAssessmentResponse"/> of <see cref="ListControlDomainInsightsByAssessmentError"/> instance.</returns>
    /// <remarks>
    /// Lists analytics data for control domains within a specified active assessment. Audit Manager supports the control domains that are provided by Amazon Web Services Control Catalog. For information about how to find a list of available control domains, see ListDomains in the Amazon Web Services Control Catalog API Reference. A control domain is listed only if at least one of the controls within that domain collected evidence on the lastUpdated date of controlDomainInsights. If this condition isn’t met, no data is listed for that domain.
    /// </remarks>
    public Task<ApiResult<ListControlDomainInsightsByAssessmentResponse, ListControlDomainInsightsByAssessmentError>> ListControlDomainInsightsByAssessmentAsResult(ListControlDomainInsightsByAssessmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/insights/control-domains-by-assessment"),
            [],
            [
                new Param("assessmentId", request.AssessmentId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlDomainInsightsByAssessmentResponse>(),
            ListControlDomainInsightsByAssessmentError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Control Insights By Control Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListControlInsightsByControlDomainResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListControlInsightsByControlDomainError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the latest analytics data for controls within a specific control domain across all active assessments. Control insights are listed only if the control belongs to the control domain that was specified and the control collected evidence on the lastUpdated date of controlInsightsMetadata. If neither of these conditions are met, no data is listed for that control.
    /// </remarks>
    public Task<ListControlInsightsByControlDomainResponse> ListControlInsightsByControlDomain(ListControlInsightsByControlDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/insights/controls"),
            [],
            [
                new Param("controlDomainId", request.ControlDomainId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlInsightsByControlDomainResponse>(),
            ListControlInsightsByControlDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Control Insights By Control Domain
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListControlInsightsByControlDomainResponse"/> of <see cref="ListControlInsightsByControlDomainError"/> instance.</returns>
    /// <remarks>
    /// Lists the latest analytics data for controls within a specific control domain across all active assessments. Control insights are listed only if the control belongs to the control domain that was specified and the control collected evidence on the lastUpdated date of controlInsightsMetadata. If neither of these conditions are met, no data is listed for that control.
    /// </remarks>
    public Task<ApiResult<ListControlInsightsByControlDomainResponse, ListControlInsightsByControlDomainError>> ListControlInsightsByControlDomainAsResult(ListControlInsightsByControlDomainRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/insights/controls"),
            [],
            [
                new Param("controlDomainId", request.ControlDomainId),
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListControlInsightsByControlDomainResponse>(),
            ListControlInsightsByControlDomainError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
