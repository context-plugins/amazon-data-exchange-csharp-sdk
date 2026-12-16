<!-- Generated file — do not edit; regenerated with the SDK. -->

# Assets — operations

Accessor: `client.Assets` · Source: `src/AmazonDataExchange/Api/Assets.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAsset

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAsset(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `DataSetId`, `RevisionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteAssetError>> DeleteAssetAsResult(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAssetRequest` | `src/AmazonDataExchange/Requests/Assets/DeleteAssetRequest.cs` |
| `DeleteAssetError` | `src/AmazonDataExchange/Errors/DeleteAssetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetAsset

- **Auth**: `options.Sigv4`
- **Signature**: `GetAsset(GetAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `DataSetId`, `RevisionId`
- **Returns**: `GetAssetResponse`
- **Result**: `Task<ApiResult<GetAssetResponse, GetAssetError>> GetAssetAsResult(GetAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAssetRequest` | `src/AmazonDataExchange/Requests/Assets/GetAssetRequest.cs` |
| `GetAssetResponse` | `src/AmazonDataExchange/Models/GetAssetResponse.cs` |
| `GetAssetError` | `src/AmazonDataExchange/Errors/GetAssetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListRevisionAssets

- **Auth**: `options.Sigv4`
- **Signature**: `ListRevisionAssets(ListRevisionAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`, `RevisionId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRevisionAssetsResponse`
- **Result**: `Task<ApiResult<ListRevisionAssetsResponse, ListRevisionAssetsError>> ListRevisionAssetsAsResult(ListRevisionAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRevisionAssetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRevisionAssetsRequest` | `src/AmazonDataExchange/Requests/Assets/ListRevisionAssetsRequest.cs` |
| `ListRevisionAssetsResponse` | `src/AmazonDataExchange/Models/ListRevisionAssetsResponse.cs` |
| `ListRevisionAssetsError` | `src/AmazonDataExchange/Errors/ListRevisionAssetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### UpdateAsset

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAsset(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AssetId`, `DataSetId`, `RevisionId`
- **Returns**: `UpdateAssetResponse`
- **Result**: `Task<ApiResult<UpdateAssetResponse, UpdateAssetError>> UpdateAssetAsResult(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAssetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAssetRequest` | `src/AmazonDataExchange/Requests/Assets/UpdateAssetRequest.cs` |
| `V1DataSetsRevisionsAssetsAssetIdRequest` | `src/AmazonDataExchange/Models/V1DataSetsRevisionsAssetsAssetIdRequest.cs` |
| `UpdateAssetResponse` | `src/AmazonDataExchange/Models/UpdateAssetResponse.cs` |
| `UpdateAssetError` | `src/AmazonDataExchange/Errors/UpdateAssetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

