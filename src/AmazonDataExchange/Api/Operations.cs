using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonDataExchange.Core;
using AmazonDataExchange.Core.Exceptions;
using AmazonDataExchange.Core.Models;
using AmazonDataExchange.Core.Request;
using AmazonDataExchange.Core.Response;
using AmazonDataExchange.Errors;
using AmazonDataExchange.Models;
using AmazonDataExchange.Requests.Operations;

namespace AmazonDataExchange.Api;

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
    /// Accept Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AcceptDataGrantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AcceptDataGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation accepts a data grant.
    /// </remarks>
    public Task<AcceptDataGrantResponse> AcceptDataGrant(AcceptDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-grants/{DataGrantArn}/accept"),
            [new TemplateParam("DataGrantArn", request.DataGrantArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AcceptDataGrantResponse>(),
            AcceptDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Accept Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="AcceptDataGrantResponse"/> of <see cref="AcceptDataGrantError"/> instance.</returns>
    /// <remarks>
    /// This operation accepts a data grant.
    /// </remarks>
    public Task<ApiResult<AcceptDataGrantResponse, AcceptDataGrantError>> AcceptDataGrantAsResult(AcceptDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-grants/{DataGrantArn}/accept"),
            [new TemplateParam("DataGrantArn", request.DataGrantArn)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AcceptDataGrantResponse>(),
            AcceptDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Received Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetReceivedDataGrantResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetReceivedDataGrantError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about a received data grant.
    /// </remarks>
    public Task<GetReceivedDataGrantResponse> GetReceivedDataGrant(GetReceivedDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/received-data-grants/{DataGrantArn}"),
            [new TemplateParam("DataGrantArn", request.DataGrantArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReceivedDataGrantResponse>(),
            GetReceivedDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Received Data Grant
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetReceivedDataGrantResponse"/> of <see cref="GetReceivedDataGrantError"/> instance.</returns>
    /// <remarks>
    /// This operation returns information about a received data grant.
    /// </remarks>
    public Task<ApiResult<GetReceivedDataGrantResponse, GetReceivedDataGrantError>> GetReceivedDataGrantAsResult(GetReceivedDataGrantRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/received-data-grants/{DataGrantArn}"),
            [new TemplateParam("DataGrantArn", request.DataGrantArn)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetReceivedDataGrantResponse>(),
            GetReceivedDataGrantError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Received Data Grants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListReceivedDataGrantsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListReceivedDataGrantsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about all received data grants.
    /// </remarks>
    public Task<ListReceivedDataGrantsResponse> ListReceivedDataGrants(ListReceivedDataGrantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/received-data-grants"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("acceptanceState", request.AcceptanceState),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListReceivedDataGrantsResponse>(),
            ListReceivedDataGrantsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Received Data Grants
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListReceivedDataGrantsResponse"/> of <see cref="ListReceivedDataGrantsError"/> instance.</returns>
    /// <remarks>
    /// This operation returns information about all received data grants.
    /// </remarks>
    public Task<ApiResult<ListReceivedDataGrantsResponse, ListReceivedDataGrantsError>> ListReceivedDataGrantsAsResult(ListReceivedDataGrantsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/received-data-grants"),
            [],
            [
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
                new Param("acceptanceState", request.AcceptanceState),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListReceivedDataGrantsResponse>(),
            ListReceivedDataGrantsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RevokeRevisionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RevokeRevisionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation revokes subscribers' access to a revision.
    /// </remarks>
    public Task<RevokeRevisionResponse> RevokeRevision(RevokeRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/revoke"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RevokeRevisionResponse>(),
            RevokeRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Revoke Revision
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RevokeRevisionResponse"/> of <see cref="RevokeRevisionError"/> instance.</returns>
    /// <remarks>
    /// This operation revokes subscribers' access to a revision.
    /// </remarks>
    public Task<ApiResult<RevokeRevisionResponse, RevokeRevisionError>> RevokeRevisionAsResult(RevokeRevisionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/revoke"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<RevokeRevisionResponse>(),
            RevokeRevisionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Api Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SendApiAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendApiAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation invokes an API Gateway API asset. The request is proxied to the provider’s API Gateway API.
    /// </remarks>
    public Task<SendApiAssetResponse> SendApiAsset(SendApiAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1"),
            [],
            [],
            [
                new HeaderParam("x-amzn-dataexchange-asset-id", request.XAmznDataexchangeAssetId),
                new HeaderParam("x-amzn-dataexchange-data-set-id", request.XAmznDataexchangeDataSetId),
                new HeaderParam("x-amzn-dataexchange-revision-id", request.XAmznDataexchangeRevisionId),
                new HeaderParam("x-amzn-dataexchange-http-method", request.XAmznDataexchangeHttpMethod),
                new HeaderParam("x-amzn-dataexchange-path", request.XAmznDataexchangePath),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendApiAssetResponse>(),
            SendApiAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Api Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SendApiAssetResponse"/> of <see cref="SendApiAssetError"/> instance.</returns>
    /// <remarks>
    /// This operation invokes an API Gateway API asset. The request is proxied to the provider’s API Gateway API.
    /// </remarks>
    public Task<ApiResult<SendApiAssetResponse, SendApiAssetError>> SendApiAssetAsResult(SendApiAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1"),
            [],
            [],
            [
                new HeaderParam("x-amzn-dataexchange-asset-id", request.XAmznDataexchangeAssetId),
                new HeaderParam("x-amzn-dataexchange-data-set-id", request.XAmznDataexchangeDataSetId),
                new HeaderParam("x-amzn-dataexchange-revision-id", request.XAmznDataexchangeRevisionId),
                new HeaderParam("x-amzn-dataexchange-http-method", request.XAmznDataexchangeHttpMethod),
                new HeaderParam("x-amzn-dataexchange-path", request.XAmznDataexchangePath),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SendApiAssetResponse>(),
            SendApiAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Data Set Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SendDataSetNotificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The type of event associated with the data set.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> SendDataSetNotification(SendDataSetNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/notification"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SendDataSetNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Send Data Set Notification
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="SendDataSetNotificationError"/> instance.</returns>
    /// <remarks>
    /// The type of event associated with the data set.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendDataSetNotificationError>> SendDataSetNotificationAsResult(SendDataSetNotificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/notification"),
            [new TemplateParam("DataSetId", request.DataSetId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SendDataSetNotificationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
