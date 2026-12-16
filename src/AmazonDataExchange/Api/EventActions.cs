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
using AmazonDataExchange.Requests.EventActions;

namespace AmazonDataExchange.Api;

public sealed class EventActions
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal EventActions(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateEventActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateEventActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation creates an event action.
    /// </remarks>
    public Task<CreateEventActionResponse> CreateEventAction(CreateEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/event-actions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventActionResponse>(),
            CreateEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateEventActionResponse"/> of <see cref="CreateEventActionError"/> instance.</returns>
    /// <remarks>
    /// This operation creates an event action.
    /// </remarks>
    public Task<ApiResult<CreateEventActionResponse, CreateEventActionError>> CreateEventActionAsResult(CreateEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/event-actions"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateEventActionResponse>(),
            CreateEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteEventActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation deletes the event action.
    /// </remarks>
    public Task<string> DeleteEventAction(DeleteEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/event-actions/{EventActionId}"),
            [new TemplateParam("EventActionId", request.EventActionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="string"/> of <see cref="DeleteEventActionError"/> instance.</returns>
    /// <remarks>
    /// This operation deletes the event action.
    /// </remarks>
    public Task<ApiResult<string, DeleteEventActionError>> DeleteEventActionAsResult(DeleteEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/event-actions/{EventActionId}"),
            [new TemplateParam("EventActionId", request.EventActionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<string>(),
            DeleteEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetEventActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEventActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation retrieves information about an event action.
    /// </remarks>
    public Task<GetEventActionResponse> GetEventAction(GetEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/event-actions/{EventActionId}"),
            [new TemplateParam("EventActionId", request.EventActionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventActionResponse>(),
            GetEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetEventActionResponse"/> of <see cref="GetEventActionError"/> instance.</returns>
    /// <remarks>
    /// This operation retrieves information about an event action.
    /// </remarks>
    public Task<ApiResult<GetEventActionResponse, GetEventActionError>> GetEventActionAsResult(GetEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/event-actions/{EventActionId}"),
            [new TemplateParam("EventActionId", request.EventActionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetEventActionResponse>(),
            GetEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListEventActionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListEventActionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation lists your event actions.
    /// </remarks>
    public Task<ListEventActionsResponse> ListEventActions(ListEventActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/event-actions"),
            [],
            [
                new Param("eventSourceId", request.EventSourceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventActionsResponse>(),
            ListEventActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Event Actions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListEventActionsResponse"/> of <see cref="ListEventActionsError"/> instance.</returns>
    /// <remarks>
    /// This operation lists your event actions.
    /// </remarks>
    public Task<ApiResult<ListEventActionsResponse, ListEventActionsError>> ListEventActionsAsResult(ListEventActionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/event-actions"),
            [],
            [
                new Param("eventSourceId", request.EventSourceId),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListEventActionsResponse>(),
            ListEventActionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateEventActionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateEventActionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This operation updates the event action.
    /// </remarks>
    public Task<UpdateEventActionResponse> UpdateEventAction(UpdateEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/event-actions/{EventActionId}"),
            [new TemplateParam("EventActionId", request.EventActionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEventActionResponse>(),
            UpdateEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Event Action
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateEventActionResponse"/> of <see cref="UpdateEventActionError"/> instance.</returns>
    /// <remarks>
    /// This operation updates the event action.
    /// </remarks>
    public Task<ApiResult<UpdateEventActionResponse, UpdateEventActionError>> UpdateEventActionAsResult(UpdateEventActionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v1/event-actions/{EventActionId}"),
            [new TemplateParam("EventActionId", request.EventActionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateEventActionResponse>(),
            UpdateEventActionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
