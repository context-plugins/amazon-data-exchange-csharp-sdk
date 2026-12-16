<!-- Generated file — do not edit; regenerated with the SDK. -->

# Revisions — operations

Accessor: `client.Revisions` · Source: `src/AmazonDataExchange/Api/Revisions.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRevision

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRevision(CreateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`
- **Returns**: `CreateRevisionResponse`
- **Result**: `Task<ApiResult<CreateRevisionResponse, CreateRevisionError>> CreateRevisionAsResult(CreateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRevisionRequest` | `src/AmazonDataExchange/Requests/Revisions/CreateRevisionRequest.cs` |
| `V1DataSetsRevisionsRequest` | `src/AmazonDataExchange/Models/V1DataSetsRevisionsRequest.cs` |
| `CreateRevisionResponse` | `src/AmazonDataExchange/Models/CreateRevisionResponse.cs` |
| `CreateRevisionError` | `src/AmazonDataExchange/Errors/CreateRevisionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### DeleteRevision

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRevision(DeleteRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`, `RevisionId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, DeleteRevisionError>> DeleteRevisionAsResult(DeleteRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRevisionRequest` | `src/AmazonDataExchange/Requests/Revisions/DeleteRevisionRequest.cs` |
| `DeleteRevisionError` | `src/AmazonDataExchange/Errors/DeleteRevisionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetRevision

- **Auth**: `options.Sigv4`
- **Signature**: `GetRevision(GetRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`, `RevisionId`
- **Returns**: `GetRevisionResponse`
- **Result**: `Task<ApiResult<GetRevisionResponse, GetRevisionError>> GetRevisionAsResult(GetRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRevisionRequest` | `src/AmazonDataExchange/Requests/Revisions/GetRevisionRequest.cs` |
| `GetRevisionResponse` | `src/AmazonDataExchange/Models/GetRevisionResponse.cs` |
| `GetRevisionError` | `src/AmazonDataExchange/Errors/GetRevisionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListDataSetRevisions

- **Auth**: `options.Sigv4`
- **Signature**: `ListDataSetRevisions(ListDataSetRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListDataSetRevisionsResponse`
- **Result**: `Task<ApiResult<ListDataSetRevisionsResponse, ListDataSetRevisionsError>> ListDataSetRevisionsAsResult(ListDataSetRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDataSetRevisionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDataSetRevisionsRequest` | `src/AmazonDataExchange/Requests/Revisions/ListDataSetRevisionsRequest.cs` |
| `ListDataSetRevisionsResponse` | `src/AmazonDataExchange/Models/ListDataSetRevisionsResponse.cs` |
| `ListDataSetRevisionsError` | `src/AmazonDataExchange/Errors/ListDataSetRevisionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### UpdateRevision

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRevision(UpdateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DataSetId`, `RevisionId`
- **Returns**: `UpdateRevisionResponse`
- **Result**: `Task<ApiResult<UpdateRevisionResponse, UpdateRevisionError>> UpdateRevisionAsResult(UpdateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRevisionRequest` | `src/AmazonDataExchange/Requests/Revisions/UpdateRevisionRequest.cs` |
| `V1DataSetsRevisionsRequestUpdateRevision` | `src/AmazonDataExchange/Models/V1DataSetsRevisionsRequestUpdateRevision.cs` |
| `UpdateRevisionResponse` | `src/AmazonDataExchange/Models/UpdateRevisionResponse.cs` |
| `UpdateRevisionError` | `src/AmazonDataExchange/Errors/UpdateRevisionError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

