<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventActions — operations

Accessor: `client.EventActions` · Source: `src/AmazonDataExchange/Api/EventActions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventAction

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventAction(CreateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateEventActionResponse`
- **Result**: `Task<ApiResult<CreateEventActionResponse, CreateEventActionError>> CreateEventActionAsResult(CreateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateEventActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceLimitExceededException([NotNullWhen(true)] out ServiceLimitExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventActionRequest` | `src/AmazonDataExchange/Requests/EventActions/CreateEventActionRequest.cs` |
| `V1EventActionsRequest` | `src/AmazonDataExchange/Models/V1EventActionsRequest.cs` |
| `CreateEventActionResponse` | `src/AmazonDataExchange/Models/CreateEventActionResponse.cs` |
| `CreateEventActionError` | `src/AmazonDataExchange/Errors/CreateEventActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ServiceLimitExceededException` | `src/AmazonDataExchange/Models/ServiceLimitExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### DeleteEventAction

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventAction(DeleteEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventActionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteEventActionError>> DeleteEventActionAsResult(DeleteEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteEventActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventActionRequest` | `src/AmazonDataExchange/Requests/EventActions/DeleteEventActionRequest.cs` |
| `DeleteEventActionError` | `src/AmazonDataExchange/Errors/DeleteEventActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetEventAction

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventAction(GetEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventActionId`
- **Returns**: `GetEventActionResponse`
- **Result**: `Task<ApiResult<GetEventActionResponse, GetEventActionError>> GetEventActionAsResult(GetEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetEventActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventActionRequest` | `src/AmazonDataExchange/Requests/EventActions/GetEventActionRequest.cs` |
| `GetEventActionResponse` | `src/AmazonDataExchange/Models/GetEventActionResponse.cs` |
| `GetEventActionError` | `src/AmazonDataExchange/Errors/GetEventActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListEventActions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEventActions(ListEventActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `eventSourceId` ← `EventSourceId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListEventActionsResponse`
- **Result**: `Task<ApiResult<ListEventActionsResponse, ListEventActionsError>> ListEventActionsAsResult(ListEventActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEventActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventActionsRequest` | `src/AmazonDataExchange/Requests/EventActions/ListEventActionsRequest.cs` |
| `ListEventActionsResponse` | `src/AmazonDataExchange/Models/ListEventActionsResponse.cs` |
| `ListEventActionsError` | `src/AmazonDataExchange/Errors/ListEventActionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### UpdateEventAction

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventAction(UpdateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventActionId`
- **Returns**: `UpdateEventActionResponse`
- **Result**: `Task<ApiResult<UpdateEventActionResponse, UpdateEventActionError>> UpdateEventActionAsResult(UpdateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateEventActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventActionRequest` | `src/AmazonDataExchange/Requests/EventActions/UpdateEventActionRequest.cs` |
| `V1EventActionsRequestUpdateEventAction` | `src/AmazonDataExchange/Models/V1EventActionsRequestUpdateEventAction.cs` |
| `UpdateEventActionResponse` | `src/AmazonDataExchange/Models/UpdateEventActionResponse.cs` |
| `UpdateEventActionError` | `src/AmazonDataExchange/Errors/UpdateEventActionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

