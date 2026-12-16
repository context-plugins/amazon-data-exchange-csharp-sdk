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
using AmazonDataExchange.Requests.Assets;

namespace AmazonDataExchange.Api;

public sealed class Assets
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Assets(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Delete Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation deletes an asset.
    /// </remarks>
    public Task<string> DeleteAsset(DeleteAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets/{AssetId}"),
            [
                new TemplateParam("AssetId", request.AssetId),
                new TemplateParam("DataSetId", request.DataSetId),
                new TemplateParam("RevisionId", request.RevisionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteAssetError"/> instance.</returns>
    /// <remarks>
    /// This operation deletes an asset.
    /// </remarks>
    public Task<ApiResult<string, DeleteAssetError>> DeleteAssetAsResult(DeleteAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets/{AssetId}"),
            [
                new TemplateParam("AssetId", request.AssetId),
                new TemplateParam("DataSetId", request.DataSetId),
                new TemplateParam("RevisionId", request.RevisionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation returns information about an asset.
    /// </remarks>
    public Task<GetAssetResponse> GetAsset(GetAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets/{AssetId}"),
            [
                new TemplateParam("AssetId", request.AssetId),
                new TemplateParam("DataSetId", request.DataSetId),
                new TemplateParam("RevisionId", request.RevisionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetResponse>(),
            GetAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetAssetResponse"/> of <see cref="GetAssetError"/> instance.</returns>
    /// <remarks>
    /// This operation returns information about an asset.
    /// </remarks>
    public Task<ApiResult<GetAssetResponse, GetAssetError>> GetAssetAsResult(GetAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets/{AssetId}"),
            [
                new TemplateParam("AssetId", request.AssetId),
                new TemplateParam("DataSetId", request.DataSetId),
                new TemplateParam("RevisionId", request.RevisionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetAssetResponse>(),
            GetAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Revision Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListRevisionAssetsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListRevisionAssetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation lists a revision's assets sorted alphabetically in descending order.
    /// </remarks>
    public Task<ListRevisionAssetsResponse> ListRevisionAssets(ListRevisionAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRevisionAssetsResponse>(),
            ListRevisionAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Revision Assets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListRevisionAssetsResponse"/> of <see cref="ListRevisionAssetsError"/> instance.</returns>
    /// <remarks>
    /// This operation lists a revision's assets sorted alphabetically in descending order.
    /// </remarks>
    public Task<ApiResult<ListRevisionAssetsResponse, ListRevisionAssetsError>> ListRevisionAssetsAsResult(ListRevisionAssetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets"),
            [new TemplateParam("DataSetId", request.DataSetId), new TemplateParam("RevisionId", request.RevisionId)],
            [new Param("maxResults", request.MaxResults), new Param("nextToken", request.NextToken)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListRevisionAssetsResponse>(),
            ListRevisionAssetsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateAssetResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAssetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation updates an asset.
    /// </remarks>
    public Task<UpdateAssetResponse> UpdateAsset(UpdateAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets/{AssetId}"),
            [
                new TemplateParam("AssetId", request.AssetId),
                new TemplateParam("DataSetId", request.DataSetId),
                new TemplateParam("RevisionId", request.RevisionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetResponse>(),
            UpdateAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Asset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateAssetResponse"/> of <see cref="UpdateAssetError"/> instance.</returns>
    /// <remarks>
    /// This operation updates an asset.
    /// </remarks>
    public Task<ApiResult<UpdateAssetResponse, UpdateAssetError>> UpdateAssetAsResult(UpdateAssetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/data-sets/{DataSetId}/revisions/{RevisionId}/assets/{AssetId}"),
            [
                new TemplateParam("AssetId", request.AssetId),
                new TemplateParam("DataSetId", request.DataSetId),
                new TemplateParam("RevisionId", request.RevisionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateAssetResponse>(),
            UpdateAssetError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
