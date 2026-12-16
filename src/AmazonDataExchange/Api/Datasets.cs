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
using AmazonDataExchange.Requests.Datasets;

namespace AmazonDataExchange.Api;

public sealed class Datasets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Datasets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation creates a data set.
    /// </remarks>
    public Task<CreateDataSetResponse> CreateDataSet(CreateDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSetResponse>(),
            CreateDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateDataSetResponse"/> of <see cref="CreateDataSetError"/> instance.</returns>
    /// <remarks>
    /// This operation creates a data set.
    /// </remarks>
    public Task<ApiResult<CreateDataSetResponse, CreateDataSetError>> CreateDataSetAsResult(CreateDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataSetResponse>(),
            CreateDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation deletes a data set.
    /// </remarks>
    public Task<string> DeleteDataSet(DeleteDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteDataSetError"/> instance.</returns>
    /// <remarks>
    /// This operation deletes a data set.
    /// </remarks>
    public Task<ApiResult<string, DeleteDataSetError>> DeleteDataSetAsResult(DeleteDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about a data set.
    /// </remarks>
    public Task<GetDataSetResponse> GetDataSet(GetDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetResponse>(),
            GetDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetDataSetResponse"/> of <see cref="GetDataSetError"/> instance.</returns>
    /// <remarks>
    /// This operation returns information about a data set.
    /// </remarks>
    public Task<ApiResult<GetDataSetResponse, GetDataSetError>> GetDataSetAsResult(GetDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataSetResponse>(),
            GetDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataSetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataSetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation lists your data sets. When listing by origin OWNED, results are sorted by CreatedAt in descending order. When listing by origin ENTITLED, there is no order.
    /// </remarks>
    public Task<ListDataSetsResponse> ListDataSets(ListDataSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("origin", request.Origin),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetsResponse>(),
            ListDataSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Sets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListDataSetsResponse"/> of <see cref="ListDataSetsError"/> instance.</returns>
    /// <remarks>
    /// This operation lists your data sets. When listing by origin OWNED, results are sorted by CreatedAt in descending order. When listing by origin ENTITLED, there is no order.
    /// </remarks>
    public Task<ApiResult<ListDataSetsResponse, ListDataSetsError>> ListDataSetsAsResult(ListDataSetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("origin", request.Origin),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataSetsResponse>(),
            ListDataSetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateDataSetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDataSetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation updates a data set.
    /// </remarks>
    public Task<UpdateDataSetResponse> UpdateDataSet(UpdateDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataSetResponse>(),
            UpdateDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Data Set
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateDataSetResponse"/> of <see cref="UpdateDataSetError"/> instance.</returns>
    /// <remarks>
    /// This operation updates a data set.
    /// </remarks>
    public Task<ApiResult<UpdateDataSetResponse, UpdateDataSetError>> UpdateDataSetAsResult(UpdateDataSetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateDataSetResponse>(),
            UpdateDataSetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
