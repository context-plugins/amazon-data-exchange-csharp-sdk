<!-- Generated file — do not edit; regenerated with the SDK. -->

# Datasets — operations

Accessor: `client.Datasets` · Source: `src/AmazonDataExchange/Api/Datasets.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDataSet(CreateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateDataSetResponse`
- **Result**: `Task<ApiResult<CreateDataSetResponse, CreateDataSetError>> CreateDataSetAsResult(CreateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetServiceLimitExceededException([NotNullWhen(true)] out ServiceLimitExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDataSetRequest` | `src/AmazonDataExchange/Requests/Datasets/CreateDataSetRequest.cs` |
| `V1DataSetsRequest` | `src/AmazonDataExchange/Models/V1DataSetsRequest.cs` |
| `CreateDataSetResponse` | `src/AmazonDataExchange/Models/CreateDataSetResponse.cs` |
| `CreateDataSetError` | `src/AmazonDataExchange/Errors/CreateDataSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ServiceLimitExceededException` | `src/AmazonDataExchange/Models/ServiceLimitExceededException.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### DeleteDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataSet(DeleteDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteDataSetError>> DeleteDataSetAsResult(DeleteDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataSetRequest` | `src/AmazonDataExchange/Requests/Datasets/DeleteDataSetRequest.cs` |
| `DeleteDataSetError` | `src/AmazonDataExchange/Errors/DeleteDataSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataSet(GetDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`
- **Returns**: `GetDataSetResponse`
- **Result**: `Task<ApiResult<GetDataSetResponse, GetDataSetError>> GetDataSetAsResult(GetDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataSetRequest` | `src/AmazonDataExchange/Requests/Datasets/GetDataSetRequest.cs` |
| `GetDataSetResponse` | `src/AmazonDataExchange/Models/GetDataSetResponse.cs` |
| `GetDataSetError` | `src/AmazonDataExchange/Errors/GetDataSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListDataSets

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSets(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `origin` ← `Origin`
- **Returns**: `ListDataSetsResponse`
- **Result**: `Task<ApiResult<ListDataSetsResponse, ListDataSetsError>> ListDataSetsAsResult(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSetsRequest` | `src/AmazonDataExchange/Requests/Datasets/ListDataSetsRequest.cs` |
| `ListDataSetsResponse` | `src/AmazonDataExchange/Models/ListDataSetsResponse.cs` |
| `ListDataSetsError` | `src/AmazonDataExchange/Errors/ListDataSetsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### UpdateDataSet

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDataSet(UpdateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`
- **Returns**: `UpdateDataSetResponse`
- **Result**: `Task<ApiResult<UpdateDataSetResponse, UpdateDataSetError>> UpdateDataSetAsResult(UpdateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDataSetError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDataSetRequest` | `src/AmazonDataExchange/Requests/Datasets/UpdateDataSetRequest.cs` |
| `V1DataSetsRequestUpdateDataSet` | `src/AmazonDataExchange/Models/V1DataSetsRequestUpdateDataSet.cs` |
| `UpdateDataSetResponse` | `src/AmazonDataExchange/Models/UpdateDataSetResponse.cs` |
| `UpdateDataSetError` | `src/AmazonDataExchange/Errors/UpdateDataSetError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

