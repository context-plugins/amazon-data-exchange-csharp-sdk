<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonDataExchange/Api/Operations.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcceptDataGrant

- **Auth**: `options.Sigv4`
- **Signature**: `AcceptDataGrant(AcceptDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataGrantArn`
- **Returns**: `AcceptDataGrantResponse`
- **Result**: `Task<ApiResult<AcceptDataGrantResponse, AcceptDataGrantError>> AcceptDataGrantAsResult(AcceptDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcceptDataGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcceptDataGrantRequest` | `src/AmazonDataExchange/Requests/Operations/AcceptDataGrantRequest.cs` |
| `AcceptDataGrantResponse` | `src/AmazonDataExchange/Models/AcceptDataGrantResponse.cs` |
| `AcceptDataGrantError` | `src/AmazonDataExchange/Errors/AcceptDataGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetReceivedDataGrant

- **Auth**: `options.Sigv4`
- **Signature**: `GetReceivedDataGrant(GetReceivedDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataGrantArn`
- **Returns**: `GetReceivedDataGrantResponse`
- **Result**: `Task<ApiResult<GetReceivedDataGrantResponse, GetReceivedDataGrantError>> GetReceivedDataGrantAsResult(GetReceivedDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetReceivedDataGrantError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetReceivedDataGrantRequest` | `src/AmazonDataExchange/Requests/Operations/GetReceivedDataGrantRequest.cs` |
| `GetReceivedDataGrantResponse` | `src/AmazonDataExchange/Models/GetReceivedDataGrantResponse.cs` |
| `GetReceivedDataGrantError` | `src/AmazonDataExchange/Errors/GetReceivedDataGrantError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListReceivedDataGrants

- **Auth**: `options.Sigv4`
- **Signature**: `ListReceivedDataGrants(ListReceivedDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `acceptanceState` ← `AcceptanceState`
- **Returns**: `ListReceivedDataGrantsResponse`
- **Result**: `Task<ApiResult<ListReceivedDataGrantsResponse, ListReceivedDataGrantsError>> ListReceivedDataGrantsAsResult(ListReceivedDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReceivedDataGrantsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReceivedDataGrantsRequest` | `src/AmazonDataExchange/Requests/Operations/ListReceivedDataGrantsRequest.cs` |
| `ListReceivedDataGrantsResponse` | `src/AmazonDataExchange/Models/ListReceivedDataGrantsResponse.cs` |
| `ListReceivedDataGrantsError` | `src/AmazonDataExchange/Errors/ListReceivedDataGrantsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### RevokeRevision

- **Auth**: `options.Sigv4`
- **Signature**: `RevokeRevision(RevokeRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`, `RevisionId`
- **Returns**: `RevokeRevisionResponse`
- **Result**: `Task<ApiResult<RevokeRevisionResponse, RevokeRevisionError>> RevokeRevisionAsResult(RevokeRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeRevisionRequest` | `src/AmazonDataExchange/Requests/Operations/RevokeRevisionRequest.cs` |
| `V1DataSetsRevisionsRevokeRequest` | `src/AmazonDataExchange/Models/V1DataSetsRevisionsRevokeRequest.cs` |
| `RevokeRevisionResponse` | `src/AmazonDataExchange/Models/RevokeRevisionResponse.cs` |
| `RevokeRevisionError` | `src/AmazonDataExchange/Errors/RevokeRevisionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### SendApiAsset

- **Auth**: `options.Sigv4`
- **Signature**: `SendApiAsset(SendApiAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmznDataexchangeAssetId`, `XAmznDataexchangeDataSetId`, `XAmznDataexchangeRevisionId`
- **Returns**: `SendApiAssetResponse`
- **Result**: `Task<ApiResult<SendApiAssetResponse, SendApiAssetError>> SendApiAssetAsResult(SendApiAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendApiAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendApiAssetRequest` | `src/AmazonDataExchange/Requests/Operations/SendApiAssetRequest.cs` |
| `SendApiAssetResponse` | `src/AmazonDataExchange/Models/SendApiAssetResponse.cs` |
| `SendApiAssetError` | `src/AmazonDataExchange/Errors/SendApiAssetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### SendDataSetNotification

- **Auth**: `options.Sigv4`
- **Signature**: `SendDataSetNotification(SendDataSetNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, SendDataSetNotificationError>> SendDataSetNotificationAsResult(SendDataSetNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SendDataSetNotificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendDataSetNotificationRequest` | `src/AmazonDataExchange/Requests/Operations/SendDataSetNotificationRequest.cs` |
| `V1DataSetsNotificationRequest` | `src/AmazonDataExchange/Models/V1DataSetsNotificationRequest.cs` |
| `SendDataSetNotificationError` | `src/AmazonDataExchange/Errors/SendDataSetNotificationError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

