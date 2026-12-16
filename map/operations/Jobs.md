<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobs — operations

Accessor: `client.Jobs` · Source: `src/AmazonDataExchange/Api/Jobs.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelJob

- **Auth**: `options.Sigv4`
- **Signature**: `CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `string`
- **Result**: `Task<ApiResult<string, CancelJobError>> CancelJobAsResult(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobRequest` | `src/AmazonDataExchange/Requests/Jobs/CancelJobRequest.cs` |
| `CancelJobError` | `src/AmazonDataExchange/Errors/CancelJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### CreateJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateJobResponse`
- **Result**: `Task<ApiResult<CreateJobResponse, CreateJobError>> CreateJobAsResult(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateJobRequest` | `src/AmazonDataExchange/Requests/Jobs/CreateJobRequest.cs` |
| `V1JobsRequest` | `src/AmazonDataExchange/Models/V1JobsRequest.cs` |
| `CreateJobResponse` | `src/AmazonDataExchange/Models/CreateJobResponse.cs` |
| `CreateJobError` | `src/AmazonDataExchange/Errors/CreateJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### GetJob

- **Auth**: `options.Sigv4`
- **Signature**: `GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `GetJobResponse`
- **Result**: `Task<ApiResult<GetJobResponse, GetJobError>> GetJobAsResult(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobRequest` | `src/AmazonDataExchange/Requests/Jobs/GetJobRequest.cs` |
| `GetJobResponse` | `src/AmazonDataExchange/Models/GetJobResponse.cs` |
| `GetJobError` | `src/AmazonDataExchange/Errors/GetJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### ListJobs

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `dataSetId` ← `DataSetId`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `revisionId` ← `RevisionId`
- **Returns**: `ListJobsResponse`
- **Result**: `Task<ApiResult<ListJobsResponse, ListJobsError>> ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobsRequest` | `src/AmazonDataExchange/Requests/Jobs/ListJobsRequest.cs` |
| `ListJobsResponse` | `src/AmazonDataExchange/Models/ListJobsResponse.cs` |
| `ListJobsError` | `src/AmazonDataExchange/Errors/ListJobsError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

### StartJob

- **Auth**: `options.Sigv4`
- **Signature**: `StartJob(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `JobId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartJobError>> StartJobAsResult(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartJobRequest` | `src/AmazonDataExchange/Requests/Jobs/StartJobRequest.cs` |
| `StartJobError` | `src/AmazonDataExchange/Errors/StartJobError.cs` |
| `ValidationExceptionModel` | `src/AmazonDataExchange/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonDataExchange/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonDataExchange/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonDataExchange/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonDataExchange/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonDataExchange/Models/InternalServerException.cs` |

