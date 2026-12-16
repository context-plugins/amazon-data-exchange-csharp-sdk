using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonDataExchange.Core;
using AmazonDataExchange.Core.Exceptions;
using AmazonDataExchange.Core.Models;
using AmazonDataExchange.Core.Request;
using AmazonDataExchange.Core.Response;
using AmazonDataExchange.Errors;
using AmazonDataExchange.Models;
using AmazonDataExchange.Requests.Revisions;

namespace AmazonDataExchange.Api;

public sealed class Revisions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Revisions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateRevisionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateRevisionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation creates a revision for a data set.
    /// </remarks>
    public Task<CreateRevisionResponse> CreateRevision(CreateRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRevisionResponse>(),
            CreateRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateRevisionResponse"/> of <see cref="CreateRevisionError"/> instance.</returns>
    /// <remarks>
    /// This operation creates a revision for a data set.
    /// </remarks>
    public Task<ApiResult<CreateRevisionResponse, CreateRevisionError>> CreateRevisionAsResult(CreateRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateRevisionResponse>(),
            CreateRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteRevisionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation deletes a revision.
    /// </remarks>
    public Task<string> DeleteRevision(DeleteRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteRevisionError"/> instance.</returns>
    /// <remarks>
    /// This operation deletes a revision.
    /// </remarks>
    public Task<ApiResult<string, DeleteRevisionError>> DeleteRevisionAsResult(DeleteRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetRevisionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRevisionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about a revision.
    /// </remarks>
    public Task<GetRevisionResponse> GetRevision(GetRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRevisionResponse>(),
            GetRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetRevisionResponse"/> of <see cref="GetRevisionError"/> instance.</returns>
    /// <remarks>
    /// This operation returns information about a revision.
    /// </remarks>
    public Task<ApiResult<GetRevisionResponse, GetRevisionError>> GetRevisionAsResult(GetRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetRevisionResponse>(),
            GetRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Set Revisions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSetRevisionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSetRevisionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation lists a data set's revisions sorted by CreatedAt in descending order.
    /// </remarks>
    public Task<ListDataSetRevisionsResponse> ListDataSetRevisions(ListDataSetRevisionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetRevisionsResponse>(),
            ListDataSetRevisionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Set Revisions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataSetRevisionsResponse"/> of <see cref="ListDataSetRevisionsError"/> instance.</returns>
    /// <remarks>
    /// This operation lists a data set's revisions sorted by CreatedAt in descending order.
    /// </remarks>
    public Task<ApiResult<ListDataSetRevisionsResponse, ListDataSetRevisionsError>> ListDataSetRevisionsAsResult(ListDataSetRevisionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetRevisionsResponse>(),
            ListDataSetRevisionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateRevisionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateRevisionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation updates a revision.
    /// </remarks>
    public Task<UpdateRevisionResponse> UpdateRevision(UpdateRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRevisionResponse>(),
            UpdateRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateRevisionResponse"/> of <see cref="UpdateRevisionError"/> instance.</returns>
    /// <remarks>
    /// This operation updates a revision.
    /// </remarks>
    public Task<ApiResult<UpdateRevisionResponse, UpdateRevisionError>> UpdateRevisionAsResult(UpdateRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateRevisionResponse>(),
            UpdateRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
