# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonDataExchangeClient](src/AmazonDataExchange/AmazonDataExchangeClient.cs)

## Assets

> Source: [Assets](src/AmazonDataExchange/Api/Assets.cs)

<details>
<summary><code>Task&lt;string&gt; DeleteAsset(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation deletes an asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.DeleteAsset(new DeleteAssetRequest
    {
        AssetId = "some example string",
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Assets.DeleteAssetAsResult(new DeleteAssetRequest
{
    AssetId = "some example string",
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAssetRequest](src/AmazonDataExchange/Requests/Assets/DeleteAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[DeleteAssetError](src/AmazonDataExchange/Errors/DeleteAssetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteAssetError&gt;&gt; DeleteAssetAsResult(DeleteAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetAssetResponse&gt; GetAsset(GetAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about an asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.GetAsset(new GetAssetRequest
    {
        AssetId = "some example string",
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type GetAssetResponse
}
catch (ApiException<GetAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Assets.GetAssetAsResult(new GetAssetRequest
{
    AssetId = "some example string",
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetAssetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAssetRequest](src/AmazonDataExchange/Requests/Assets/GetAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetAssetResponse](src/AmazonDataExchange/Models/GetAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetAssetError](src/AmazonDataExchange/Errors/GetAssetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetAssetResponse, GetAssetError&gt;&gt; GetAssetAsResult(GetAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRevisionAssetsResponse&gt; ListRevisionAssets(ListRevisionAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists a revision's assets sorted alphabetically in descending order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.ListRevisionAssets(new ListRevisionAssetsRequest
    {
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type ListRevisionAssetsResponse
}
catch (ApiException<ListRevisionAssetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Assets.ListRevisionAssetsAsResult(new ListRevisionAssetsRequest
{
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListRevisionAssetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRevisionAssetsRequest](src/AmazonDataExchange/Requests/Assets/ListRevisionAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRevisionAssetsResponse](src/AmazonDataExchange/Models/ListRevisionAssetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListRevisionAssetsError](src/AmazonDataExchange/Errors/ListRevisionAssetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListRevisionAssetsResponse, ListRevisionAssetsError&gt;&gt; ListRevisionAssetsAsResult(ListRevisionAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateAssetResponse&gt; UpdateAsset(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation updates an asset.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Assets.UpdateAsset(new UpdateAssetRequest
    {
        AssetId = "some example string",
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateAssetResponse
}
catch (ApiException<UpdateAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Assets.UpdateAssetAsResult(new UpdateAssetRequest
{
    AssetId = "some example string",
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateAssetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAssetRequest](src/AmazonDataExchange/Requests/Assets/UpdateAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateAssetResponse](src/AmazonDataExchange/Models/UpdateAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[UpdateAssetError](src/AmazonDataExchange/Errors/UpdateAssetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateAssetResponse, UpdateAssetError&gt;&gt; UpdateAssetAsResult(UpdateAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DataGrants

> Source: [DataGrants](src/AmazonDataExchange/Api/DataGrants.cs)

<details>
<summary><code>Task&lt;CreateDataGrantResponse&gt; CreateDataGrant(CreateDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation creates a data grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataGrants.CreateDataGrant(new CreateDataGrantRequest());
    // TODO: Handle 'response' of type CreateDataGrantResponse
}
catch (ApiException<CreateDataGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataGrants.CreateDataGrantAsResult(new CreateDataGrantRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDataGrantResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataGrantRequest](src/AmazonDataExchange/Requests/DataGrants/CreateDataGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataGrantResponse](src/AmazonDataExchange/Models/CreateDataGrantResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[CreateDataGrantError](src/AmazonDataExchange/Errors/CreateDataGrantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDataGrantResponse, CreateDataGrantError&gt;&gt; CreateDataGrantAsResult(CreateDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteDataGrant(DeleteDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation deletes a data grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataGrants.DeleteDataGrant(new DeleteDataGrantRequest
    {
        DataGrantId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteDataGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataGrants.DeleteDataGrantAsResult(new DeleteDataGrantRequest
{
    DataGrantId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataGrantRequest](src/AmazonDataExchange/Requests/DataGrants/DeleteDataGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[DeleteDataGrantError](src/AmazonDataExchange/Errors/DeleteDataGrantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteDataGrantError&gt;&gt; DeleteDataGrantAsResult(DeleteDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataGrantResponse&gt; GetDataGrant(GetDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about a data grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataGrants.GetDataGrant(new GetDataGrantRequest
    {
        DataGrantId = "some example string",
    });
    // TODO: Handle 'response' of type GetDataGrantResponse
}
catch (ApiException<GetDataGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataGrants.GetDataGrantAsResult(new GetDataGrantRequest
{
    DataGrantId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataGrantResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataGrantRequest](src/AmazonDataExchange/Requests/DataGrants/GetDataGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataGrantResponse](src/AmazonDataExchange/Models/GetDataGrantResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetDataGrantError](src/AmazonDataExchange/Errors/GetDataGrantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataGrantResponse, GetDataGrantError&gt;&gt; GetDataGrantAsResult(GetDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataGrantsResponse&gt; ListDataGrants(ListDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about all data grants.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DataGrants.ListDataGrants(new ListDataGrantsRequest());
    // TODO: Handle 'response' of type ListDataGrantsResponse
}
catch (ApiException<ListDataGrantsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.DataGrants.ListDataGrantsAsResult(new ListDataGrantsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataGrantsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataGrantsRequest](src/AmazonDataExchange/Requests/DataGrants/ListDataGrantsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataGrantsResponse](src/AmazonDataExchange/Models/ListDataGrantsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListDataGrantsError](src/AmazonDataExchange/Errors/ListDataGrantsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataGrantsResponse, ListDataGrantsError&gt;&gt; ListDataGrantsAsResult(ListDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Datasets

> Source: [Datasets](src/AmazonDataExchange/Api/Datasets.cs)

<details>
<summary><code>Task&lt;CreateDataSetResponse&gt; CreateDataSet(CreateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation creates a data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.CreateDataSet(new CreateDataSetRequest());
    // TODO: Handle 'response' of type CreateDataSetResponse
}
catch (ApiException<CreateDataSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.CreateDataSetAsResult(new CreateDataSetRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateDataSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDataSetRequest](src/AmazonDataExchange/Requests/Datasets/CreateDataSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateDataSetResponse](src/AmazonDataExchange/Models/CreateDataSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[CreateDataSetError](src/AmazonDataExchange/Errors/CreateDataSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateDataSetResponse, CreateDataSetError&gt;&gt; CreateDataSetAsResult(CreateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteDataSet(DeleteDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation deletes a data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DeleteDataSet(new DeleteDataSetRequest { DataSetId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteDataSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.DeleteDataSetAsResult(new DeleteDataSetRequest
{
    DataSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDataSetRequest](src/AmazonDataExchange/Requests/Datasets/DeleteDataSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[DeleteDataSetError](src/AmazonDataExchange/Errors/DeleteDataSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteDataSetError&gt;&gt; DeleteDataSetAsResult(DeleteDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetDataSetResponse&gt; GetDataSet(GetDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about a data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.GetDataSet(new GetDataSetRequest { DataSetId = "some example string" });
    // TODO: Handle 'response' of type GetDataSetResponse
}
catch (ApiException<GetDataSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.GetDataSetAsResult(new GetDataSetRequest { DataSetId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetDataSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDataSetRequest](src/AmazonDataExchange/Requests/Datasets/GetDataSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetDataSetResponse](src/AmazonDataExchange/Models/GetDataSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetDataSetError](src/AmazonDataExchange/Errors/GetDataSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetDataSetResponse, GetDataSetError&gt;&gt; GetDataSetAsResult(GetDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSetsResponse&gt; ListDataSets(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists your data sets. When listing by origin OWNED, results are sorted by CreatedAt in descending order. When listing by origin ENTITLED, there is no order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.ListDataSets(new ListDataSetsRequest());
    // TODO: Handle 'response' of type ListDataSetsResponse
}
catch (ApiException<ListDataSetsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.ListDataSetsAsResult(new ListDataSetsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataSetsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSetsRequest](src/AmazonDataExchange/Requests/Datasets/ListDataSetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSetsResponse](src/AmazonDataExchange/Models/ListDataSetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListDataSetsError](src/AmazonDataExchange/Errors/ListDataSetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataSetsResponse, ListDataSetsError&gt;&gt; ListDataSetsAsResult(ListDataSetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateDataSetResponse&gt; UpdateDataSet(UpdateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation updates a data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.UpdateDataSet(new UpdateDataSetRequest { DataSetId = "some example string" });
    // TODO: Handle 'response' of type UpdateDataSetResponse
}
catch (ApiException<UpdateDataSetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Datasets.UpdateDataSetAsResult(new UpdateDataSetRequest
{
    DataSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateDataSetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDataSetRequest](src/AmazonDataExchange/Requests/Datasets/UpdateDataSetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateDataSetResponse](src/AmazonDataExchange/Models/UpdateDataSetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[UpdateDataSetError](src/AmazonDataExchange/Errors/UpdateDataSetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateDataSetResponse, UpdateDataSetError&gt;&gt; UpdateDataSetAsResult(UpdateDataSetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventActions

> Source: [EventActions](src/AmazonDataExchange/Api/EventActions.cs)

<details>
<summary><code>Task&lt;CreateEventActionResponse&gt; CreateEventAction(CreateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation creates an event action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventActions.CreateEventAction(new CreateEventActionRequest());
    // TODO: Handle 'response' of type CreateEventActionResponse
}
catch (ApiException<CreateEventActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventActions.CreateEventActionAsResult(new CreateEventActionRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateEventActionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventActionRequest](src/AmazonDataExchange/Requests/EventActions/CreateEventActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateEventActionResponse](src/AmazonDataExchange/Models/CreateEventActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[CreateEventActionError](src/AmazonDataExchange/Errors/CreateEventActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateEventActionResponse, CreateEventActionError&gt;&gt; CreateEventActionAsResult(CreateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteEventAction(DeleteEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation deletes the event action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventActions.DeleteEventAction(new DeleteEventActionRequest
    {
        EventActionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteEventActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventActions.DeleteEventActionAsResult(new DeleteEventActionRequest
{
    EventActionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventActionRequest](src/AmazonDataExchange/Requests/EventActions/DeleteEventActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[DeleteEventActionError](src/AmazonDataExchange/Errors/DeleteEventActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteEventActionError&gt;&gt; DeleteEventActionAsResult(DeleteEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetEventActionResponse&gt; GetEventAction(GetEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation retrieves information about an event action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventActions.GetEventAction(new GetEventActionRequest
    {
        EventActionId = "some example string",
    });
    // TODO: Handle 'response' of type GetEventActionResponse
}
catch (ApiException<GetEventActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventActions.GetEventActionAsResult(new GetEventActionRequest
{
    EventActionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetEventActionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventActionRequest](src/AmazonDataExchange/Requests/EventActions/GetEventActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetEventActionResponse](src/AmazonDataExchange/Models/GetEventActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetEventActionError](src/AmazonDataExchange/Errors/GetEventActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetEventActionResponse, GetEventActionError&gt;&gt; GetEventActionAsResult(GetEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListEventActionsResponse&gt; ListEventActions(ListEventActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists your event actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventActions.ListEventActions(new ListEventActionsRequest());
    // TODO: Handle 'response' of type ListEventActionsResponse
}
catch (ApiException<ListEventActionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventActions.ListEventActionsAsResult(new ListEventActionsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListEventActionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventActionsRequest](src/AmazonDataExchange/Requests/EventActions/ListEventActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListEventActionsResponse](src/AmazonDataExchange/Models/ListEventActionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListEventActionsError](src/AmazonDataExchange/Errors/ListEventActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListEventActionsResponse, ListEventActionsError&gt;&gt; ListEventActionsAsResult(ListEventActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateEventActionResponse&gt; UpdateEventAction(UpdateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation updates the event action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.EventActions.UpdateEventAction(new UpdateEventActionRequest
    {
        EventActionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateEventActionResponse
}
catch (ApiException<UpdateEventActionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.EventActions.UpdateEventActionAsResult(new UpdateEventActionRequest
{
    EventActionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateEventActionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventActionRequest](src/AmazonDataExchange/Requests/EventActions/UpdateEventActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateEventActionResponse](src/AmazonDataExchange/Models/UpdateEventActionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[UpdateEventActionError](src/AmazonDataExchange/Errors/UpdateEventActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateEventActionResponse, UpdateEventActionError&gt;&gt; UpdateEventActionAsResult(UpdateEventActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Jobs

> Source: [Jobs](src/AmazonDataExchange/Api/Jobs.cs)

<details>
<summary><code>Task&lt;string&gt; CancelJob(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation cancels a job. Jobs can be cancelled only when they are in the WAITING state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CancelJob(new CancelJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CancelJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.CancelJobAsResult(new CancelJobRequest { JobId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelJobRequest](src/AmazonDataExchange/Requests/Jobs/CancelJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[CancelJobError](src/AmazonDataExchange/Errors/CancelJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, CancelJobError&gt;&gt; CancelJobAsResult(CancelJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateJobResponse&gt; CreateJob(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation creates a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.CreateJob(new CreateJobRequest());
    // TODO: Handle 'response' of type CreateJobResponse
}
catch (ApiException<CreateJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.CreateJobAsResult(new CreateJobRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateJobRequest](src/AmazonDataExchange/Requests/Jobs/CreateJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateJobResponse](src/AmazonDataExchange/Models/CreateJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[CreateJobError](src/AmazonDataExchange/Errors/CreateJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateJobResponse, CreateJobError&gt;&gt; CreateJobAsResult(CreateJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetJobResponse&gt; GetJob(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.GetJob(new GetJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type GetJobResponse
}
catch (ApiException<GetJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.GetJobAsResult(new GetJobRequest { JobId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetJobResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobRequest](src/AmazonDataExchange/Requests/Jobs/GetJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetJobResponse](src/AmazonDataExchange/Models/GetJobResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetJobError](src/AmazonDataExchange/Errors/GetJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetJobResponse, GetJobError&gt;&gt; GetJobAsResult(GetJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListJobsResponse&gt; ListJobs(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists your jobs sorted by CreatedAt in descending order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.ListJobs(new ListJobsRequest());
    // TODO: Handle 'response' of type ListJobsResponse
}
catch (ApiException<ListJobsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.ListJobsAsResult(new ListJobsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListJobsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListJobsRequest](src/AmazonDataExchange/Requests/Jobs/ListJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListJobsResponse](src/AmazonDataExchange/Models/ListJobsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListJobsError](src/AmazonDataExchange/Errors/ListJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListJobsResponse, ListJobsError&gt;&gt; ListJobsAsResult(ListJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; StartJob(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation starts a job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Jobs.StartJob(new StartJobRequest { JobId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<StartJobError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Jobs.StartJobAsResult(new StartJobRequest { JobId = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartJobRequest](src/AmazonDataExchange/Requests/Jobs/StartJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[StartJobError](src/AmazonDataExchange/Errors/StartJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, StartJobError&gt;&gt; StartJobAsResult(StartJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonDataExchange/Api/Operations.cs)

<details>
<summary><code>Task&lt;AcceptDataGrantResponse&gt; AcceptDataGrant(AcceptDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation accepts a data grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.AcceptDataGrant(new AcceptDataGrantRequest
    {
        DataGrantArn = "some example string",
    });
    // TODO: Handle 'response' of type AcceptDataGrantResponse
}
catch (ApiException<AcceptDataGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AcceptDataGrantAsResult(new AcceptDataGrantRequest
{
    DataGrantArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type AcceptDataGrantResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcceptDataGrantRequest](src/AmazonDataExchange/Requests/Operations/AcceptDataGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[AcceptDataGrantResponse](src/AmazonDataExchange/Models/AcceptDataGrantResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[AcceptDataGrantError](src/AmazonDataExchange/Errors/AcceptDataGrantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;AcceptDataGrantResponse, AcceptDataGrantError&gt;&gt; AcceptDataGrantAsResult(AcceptDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetReceivedDataGrantResponse&gt; GetReceivedDataGrant(GetReceivedDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about a received data grant.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetReceivedDataGrant(new GetReceivedDataGrantRequest
    {
        DataGrantArn = "some example string",
    });
    // TODO: Handle 'response' of type GetReceivedDataGrantResponse
}
catch (ApiException<GetReceivedDataGrantError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.GetReceivedDataGrantAsResult(new GetReceivedDataGrantRequest
{
    DataGrantArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetReceivedDataGrantResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetReceivedDataGrantRequest](src/AmazonDataExchange/Requests/Operations/GetReceivedDataGrantRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetReceivedDataGrantResponse](src/AmazonDataExchange/Models/GetReceivedDataGrantResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetReceivedDataGrantError](src/AmazonDataExchange/Errors/GetReceivedDataGrantError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetReceivedDataGrantResponse, GetReceivedDataGrantError&gt;&gt; GetReceivedDataGrantAsResult(GetReceivedDataGrantRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListReceivedDataGrantsResponse&gt; ListReceivedDataGrants(ListReceivedDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about all received data grants.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListReceivedDataGrants(new ListReceivedDataGrantsRequest());
    // TODO: Handle 'response' of type ListReceivedDataGrantsResponse
}
catch (ApiException<ListReceivedDataGrantsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListReceivedDataGrantsAsResult(new ListReceivedDataGrantsRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListReceivedDataGrantsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReceivedDataGrantsRequest](src/AmazonDataExchange/Requests/Operations/ListReceivedDataGrantsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListReceivedDataGrantsResponse](src/AmazonDataExchange/Models/ListReceivedDataGrantsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListReceivedDataGrantsError](src/AmazonDataExchange/Errors/ListReceivedDataGrantsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListReceivedDataGrantsResponse, ListReceivedDataGrantsError&gt;&gt; ListReceivedDataGrantsAsResult(ListReceivedDataGrantsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RevokeRevisionResponse&gt; RevokeRevision(RevokeRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation revokes subscribers' access to a revision.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RevokeRevision(new RevokeRevisionRequest
    {
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type RevokeRevisionResponse
}
catch (ApiException<RevokeRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RevokeRevisionAsResult(new RevokeRevisionRequest
{
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RevokeRevisionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeRevisionRequest](src/AmazonDataExchange/Requests/Operations/RevokeRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RevokeRevisionResponse](src/AmazonDataExchange/Models/RevokeRevisionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[RevokeRevisionError](src/AmazonDataExchange/Errors/RevokeRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RevokeRevisionResponse, RevokeRevisionError&gt;&gt; RevokeRevisionAsResult(RevokeRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SendApiAssetResponse&gt; SendApiAsset(SendApiAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation invokes an API Gateway API asset. The request is proxied to the provider’s API Gateway API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SendApiAsset(new SendApiAssetRequest
    {
        XAmznDataexchangeAssetId = "some example string",
        XAmznDataexchangeDataSetId = "some example string",
        XAmznDataexchangeRevisionId = "some example string",
    });
    // TODO: Handle 'response' of type SendApiAssetResponse
}
catch (ApiException<SendApiAssetError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SendApiAssetAsResult(new SendApiAssetRequest
{
    XAmznDataexchangeAssetId = "some example string",
    XAmznDataexchangeDataSetId = "some example string",
    XAmznDataexchangeRevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type SendApiAssetResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendApiAssetRequest](src/AmazonDataExchange/Requests/Operations/SendApiAssetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SendApiAssetResponse](src/AmazonDataExchange/Models/SendApiAssetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[SendApiAssetError](src/AmazonDataExchange/Errors/SendApiAssetError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;SendApiAssetResponse, SendApiAssetError&gt;&gt; SendApiAssetAsResult(SendApiAssetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendDataSetNotification(SendDataSetNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The type of event associated with the data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SendDataSetNotification(new SendDataSetNotificationRequest
    {
        DataSetId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SendDataSetNotificationError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.SendDataSetNotificationAsResult(new SendDataSetNotificationRequest
{
    DataSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendDataSetNotificationRequest](src/AmazonDataExchange/Requests/Operations/SendDataSetNotificationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[SendDataSetNotificationError](src/AmazonDataExchange/Errors/SendDataSetNotificationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, SendDataSetNotificationError&gt;&gt; SendDataSetNotificationAsResult(SendDataSetNotificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Revisions

> Source: [Revisions](src/AmazonDataExchange/Api/Revisions.cs)

<details>
<summary><code>Task&lt;CreateRevisionResponse&gt; CreateRevision(CreateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation creates a revision for a data set.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.CreateRevision(new CreateRevisionRequest
    {
        DataSetId = "some example string",
    });
    // TODO: Handle 'response' of type CreateRevisionResponse
}
catch (ApiException<CreateRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Revisions.CreateRevisionAsResult(new CreateRevisionRequest
{
    DataSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateRevisionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRevisionRequest](src/AmazonDataExchange/Requests/Revisions/CreateRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateRevisionResponse](src/AmazonDataExchange/Models/CreateRevisionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[CreateRevisionError](src/AmazonDataExchange/Errors/CreateRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateRevisionResponse, CreateRevisionError&gt;&gt; CreateRevisionAsResult(CreateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; DeleteRevision(DeleteRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation deletes a revision.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.DeleteRevision(new DeleteRevisionRequest
    {
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<DeleteRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Revisions.DeleteRevisionAsResult(new DeleteRevisionRequest
{
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRevisionRequest](src/AmazonDataExchange/Requests/Revisions/DeleteRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[DeleteRevisionError](src/AmazonDataExchange/Errors/DeleteRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, DeleteRevisionError&gt;&gt; DeleteRevisionAsResult(DeleteRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetRevisionResponse&gt; GetRevision(GetRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation returns information about a revision.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.GetRevision(new GetRevisionRequest
    {
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type GetRevisionResponse
}
catch (ApiException<GetRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Revisions.GetRevisionAsResult(new GetRevisionRequest
{
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type GetRevisionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRevisionRequest](src/AmazonDataExchange/Requests/Revisions/GetRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetRevisionResponse](src/AmazonDataExchange/Models/GetRevisionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[GetRevisionError](src/AmazonDataExchange/Errors/GetRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;GetRevisionResponse, GetRevisionError&gt;&gt; GetRevisionAsResult(GetRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDataSetRevisionsResponse&gt; ListDataSetRevisions(ListDataSetRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists a data set's revisions sorted by CreatedAt in descending order.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.ListDataSetRevisions(new ListDataSetRevisionsRequest
    {
        DataSetId = "some example string",
    });
    // TODO: Handle 'response' of type ListDataSetRevisionsResponse
}
catch (ApiException<ListDataSetRevisionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Revisions.ListDataSetRevisionsAsResult(new ListDataSetRevisionsRequest
{
    DataSetId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListDataSetRevisionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDataSetRevisionsRequest](src/AmazonDataExchange/Requests/Revisions/ListDataSetRevisionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDataSetRevisionsResponse](src/AmazonDataExchange/Models/ListDataSetRevisionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[ListDataSetRevisionsError](src/AmazonDataExchange/Errors/ListDataSetRevisionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListDataSetRevisionsResponse, ListDataSetRevisionsError&gt;&gt; ListDataSetRevisionsAsResult(ListDataSetRevisionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRevisionResponse&gt; UpdateRevision(UpdateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation updates a revision.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Revisions.UpdateRevision(new UpdateRevisionRequest
    {
        DataSetId = "some example string",
        RevisionId = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRevisionResponse
}
catch (ApiException<UpdateRevisionError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Revisions.UpdateRevisionAsResult(new UpdateRevisionRequest
{
    DataSetId = "some example string",
    RevisionId = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateRevisionResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRevisionRequest](src/AmazonDataExchange/Requests/Revisions/UpdateRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRevisionResponse](src/AmazonDataExchange/Models/UpdateRevisionResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[UpdateRevisionError](src/AmazonDataExchange/Errors/UpdateRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateRevisionResponse, UpdateRevisionError&gt;&gt; UpdateRevisionAsResult(UpdateRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonDataExchange/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists the tags on the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonDataExchange/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonDataExchange/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDataExchange/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, RawError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation tags a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonDataExchange/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDataExchange/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, RawError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation removes one or more tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type string
}
else if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonDataExchange/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonDataExchange/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonDataExchange/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;string, RawError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

