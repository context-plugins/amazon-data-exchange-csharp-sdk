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
using AmazonDataExchange.Requests.DataGrants;

namespace AmazonDataExchange.Api;

public sealed class DataGrants
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal DataGrants(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateDataGrantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDataGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation creates a data grant.
    /// </remarks>
    public Task<CreateDataGrantResponse> CreateDataGrant(CreateDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-grants"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateDataGrantResponse>(),
            CreateDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDataGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation deletes a data grant.
    /// </remarks>
    public Task<string> DeleteDataGrant(DeleteDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-grants/{DataGrantId}"),
            [new TemplateParam("DataGrantId", request.DataGrantId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetDataGrantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDataGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about a data grant.
    /// </remarks>
    public Task<GetDataGrantResponse> GetDataGrant(GetDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-grants/{DataGrantId}"),
            [new TemplateParam("DataGrantId", request.DataGrantId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetDataGrantResponse>(),
            GetDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Data Grants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListDataGrantsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDataGrantsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about all data grants.
    /// </remarks>
    public Task<ListDataGrantsResponse> ListDataGrants(ListDataGrantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-grants"),
            [],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListDataGrantsResponse>(),
            ListDataGrantsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
