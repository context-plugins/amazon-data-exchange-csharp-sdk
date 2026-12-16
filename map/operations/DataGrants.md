<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataGrants — operations

Accessor: `client.DataGrants` · Source: `src/AmazonDataExchange/Api/DataGrants.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataGrant

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataGrant(CreateDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDataGrantResponse`
- **Result**: `Task<ApiResult<CreateDataGrantResponse, CreateDataGrantError>> CreateDataGrantAsResult(CreateDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceLimitExceededException([NotNullWhen(true)] out ServiceLimitExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataGrantRequest` | `src/AmazonDataExchange/Requests/DataGrants/CreateDataGrantRequest.cs` |
| `V1DataGrantsRequest` | `src/AmazonDataExchange/Models/V1DataGrantsRequest.cs` |
| `CreateDataGrantResponse` | `src/AmazonDataExchange/Models/CreateDataGrantResponse.cs` |
| `CreateDataGrantError` | `src/AmazonDataExchange/Errors/CreateDataGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ServiceLimitExceededException` | `src/AmazonDataExchange/Models/ServiceLimitExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### DeleteDataGrant

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataGrant(DeleteDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataGrantId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteDataGrantError>> DeleteDataGrantAsResult(DeleteDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataGrantRequest` | `src/AmazonDataExchange/Requests/DataGrants/DeleteDataGrantRequest.cs` |
| `DeleteDataGrantError` | `src/AmazonDataExchange/Errors/DeleteDataGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetDataGrant

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataGrant(GetDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataGrantId`
- **Returns**: `GetDataGrantResponse`
- **Result**: `Task<ApiResult<GetDataGrantResponse, GetDataGrantError>> GetDataGrantAsResult(GetDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataGrantRequest` | `src/AmazonDataExchange/Requests/DataGrants/GetDataGrantRequest.cs` |
| `GetDataGrantResponse` | `src/AmazonDataExchange/Models/GetDataGrantResponse.cs` |
| `GetDataGrantError` | `src/AmazonDataExchange/Errors/GetDataGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListDataGrants

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataGrants(ListDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDataGrantsResponse`
- **Result**: `Task<ApiResult<ListDataGrantsResponse, ListDataGrantsError>> ListDataGrantsAsResult(ListDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataGrantsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataGrantsRequest` | `src/AmazonDataExchange/Requests/DataGrants/ListDataGrantsRequest.cs` |
| `ListDataGrantsResponse` | `src/AmazonDataExchange/Models/ListDataGrantsResponse.cs` |
| `ListDataGrantsError` | `src/AmazonDataExchange/Errors/ListDataGrantsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

