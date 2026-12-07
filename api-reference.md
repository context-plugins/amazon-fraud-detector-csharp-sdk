# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonFraudDetectorClient](src/AmazonFraudDetector/AmazonFraudDetectorClient.cs)

## BatchImportJob

> Source: [BatchImportJob](src/AmazonFraudDetector/Api/BatchImportJob.cs)

<details>
<summary><code>Task CancelBatchImportJob(CancelBatchImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels an in-progress batch import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchImportJob.CancelBatchImportJob(new CancelBatchImportJobOperationRequest
    {
        XAmzTarget = XAmzTarget.AwsHawksNestServiceFacadeCancelBatchImportJob,
    });
}
catch (ApiException<CancelBatchImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelBatchImportJobOperationRequest](src/AmazonFraudDetector/Requests/BatchImportJob/CancelBatchImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CancelBatchImportJobError](src/AmazonFraudDetector/Errors/CancelBatchImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateBatchImportJob(CreateBatchImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a batch import job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchImportJob.CreateBatchImportJob(new CreateBatchImportJobOperationRequest
    {
        XAmzTarget = XAmzTargetCreateBatchImportJob.AwsHawksNestServiceFacadeCreateBatchImportJob,
    });
}
catch (ApiException<CreateBatchImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBatchImportJobOperationRequest](src/AmazonFraudDetector/Requests/BatchImportJob/CreateBatchImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateBatchImportJobError](src/AmazonFraudDetector/Errors/CreateBatchImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteBatchImportJob(DeleteBatchImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified batch import job ID record. This action does not delete the data that was batch imported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchImportJob.DeleteBatchImportJob(new DeleteBatchImportJobOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteBatchImportJob.AwsHawksNestServiceFacadeDeleteBatchImportJob,
    });
}
catch (ApiException<DeleteBatchImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBatchImportJobOperationRequest](src/AmazonFraudDetector/Requests/BatchImportJob/DeleteBatchImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteBatchImportJobError](src/AmazonFraudDetector/Errors/DeleteBatchImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetBatchImportJobs(GetBatchImportJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all batch import jobs or a specific job of the specified ID. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 50 records per page. If you provide a maxResults, the value must be between 1 and 50. To get the next page results, provide the pagination token from the GetBatchImportJobsResponse as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchImportJob.GetBatchImportJobs(new GetBatchImportJobsOperationRequest
    {
        XAmzTarget = XAmzTargetGetBatchImportJobs.AwsHawksNestServiceFacadeGetBatchImportJobs,
    });
}
catch (ApiException<GetBatchImportJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchImportJobsOperationRequest](src/AmazonFraudDetector/Requests/BatchImportJob/GetBatchImportJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetBatchImportJobsError](src/AmazonFraudDetector/Errors/GetBatchImportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## BatchPredictionJob

> Source: [BatchPredictionJob](src/AmazonFraudDetector/Api/BatchPredictionJob.cs)

<details>
<summary><code>Task CancelBatchPredictionJob(CancelBatchPredictionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the specified batch prediction job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchPredictionJob.CancelBatchPredictionJob(new CancelBatchPredictionJobOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorBatchPredictionJobApi.AwsHawksNestServiceFacadeCancelBatchPredictionJob,
    });
}
catch (ApiException<CancelBatchPredictionJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelBatchPredictionJobOperationRequest](src/AmazonFraudDetector/Requests/BatchPredictionJob/CancelBatchPredictionJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CancelBatchPredictionJobError](src/AmazonFraudDetector/Errors/CancelBatchPredictionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateBatchPredictionJob(CreateBatchPredictionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a batch prediction job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchPredictionJob.CreateBatchPredictionJob(new CreateBatchPredictionJobOperationRequest
    {
        XAmzTarget = XAmzTargetCreateBatchPredictionJob.AwsHawksNestServiceFacadeCreateBatchPredictionJob,
    });
}
catch (ApiException<CreateBatchPredictionJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateBatchPredictionJobOperationRequest](src/AmazonFraudDetector/Requests/BatchPredictionJob/CreateBatchPredictionJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateBatchPredictionJobError](src/AmazonFraudDetector/Errors/CreateBatchPredictionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteBatchPredictionJob(DeleteBatchPredictionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a batch prediction job.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchPredictionJob.DeleteBatchPredictionJob(new DeleteBatchPredictionJobOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteBatchPredictionJob.AwsHawksNestServiceFacadeDeleteBatchPredictionJob,
    });
}
catch (ApiException<DeleteBatchPredictionJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteBatchPredictionJobOperationRequest](src/AmazonFraudDetector/Requests/BatchPredictionJob/DeleteBatchPredictionJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteBatchPredictionJobError](src/AmazonFraudDetector/Errors/DeleteBatchPredictionJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetBatchPredictionJobs(GetBatchPredictionJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all batch prediction jobs or a specific job if you specify a job ID. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 50 records per page. If you provide a maxResults, the value must be between 1 and 50. To get the next page results, provide the pagination token from the GetBatchPredictionJobsResponse as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.BatchPredictionJob.GetBatchPredictionJobs(new GetBatchPredictionJobsOperationRequest
    {
        XAmzTarget = XAmzTargetGetBatchPredictionJobs.AwsHawksNestServiceFacadeGetBatchPredictionJobs,
    });
}
catch (ApiException<GetBatchPredictionJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBatchPredictionJobsOperationRequest](src/AmazonFraudDetector/Requests/BatchPredictionJob/GetBatchPredictionJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetBatchPredictionJobsError](src/AmazonFraudDetector/Errors/GetBatchPredictionJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DetectorVersion

> Source: [DetectorVersion](src/AmazonFraudDetector/Api/DetectorVersion.cs)

<details>
<summary><code>Task CreateDetectorVersion(CreateDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a detector version. The detector version starts in a DRAFT status.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DetectorVersion.CreateDetectorVersion(new CreateDetectorVersionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorDetectorVersionApi.AwsHawksNestServiceFacadeCreateDetectorVersion,
    });
}
catch (ApiException<CreateDetectorVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDetectorVersionOperationRequest](src/AmazonFraudDetector/Requests/DetectorVersion/CreateDetectorVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateDetectorVersionError](src/AmazonFraudDetector/Errors/CreateDetectorVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDetectorVersion(DeleteDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the detector version. You cannot delete detector versions that are in ACTIVE status. When you delete a detector version, Amazon Fraud Detector permanently deletes the detector and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DetectorVersion.DeleteDetectorVersion(new DeleteDetectorVersionOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDetectorVersion.AwsHawksNestServiceFacadeDeleteDetectorVersion,
    });
}
catch (ApiException<DeleteDetectorVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDetectorVersionOperationRequest](src/AmazonFraudDetector/Requests/DetectorVersion/DeleteDetectorVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteDetectorVersionError](src/AmazonFraudDetector/Errors/DeleteDetectorVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDetectorVersion(GetDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a particular detector version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DetectorVersion.GetDetectorVersion(new GetDetectorVersionOperationRequest
    {
        XAmzTarget = XAmzTargetGetDetectorVersion.AwsHawksNestServiceFacadeGetDetectorVersion,
    });
}
catch (ApiException<GetDetectorVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDetectorVersionOperationRequest](src/AmazonFraudDetector/Requests/DetectorVersion/GetDetectorVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetDetectorVersionError](src/AmazonFraudDetector/Errors/GetDetectorVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDetectorVersion(UpdateDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a detector version. The detector version attributes that you can update include models, external model endpoints, rules, rule execution mode, and description. You can only update a DRAFT detector version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.DetectorVersion.UpdateDetectorVersion(new UpdateDetectorVersionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDetectorVersion.AwsHawksNestServiceFacadeUpdateDetectorVersion,
    });
}
catch (ApiException<UpdateDetectorVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDetectorVersionOperationRequest](src/AmazonFraudDetector/Requests/DetectorVersion/UpdateDetectorVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateDetectorVersionError](src/AmazonFraudDetector/Errors/UpdateDetectorVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Detectors

> Source: [Detectors](src/AmazonFraudDetector/Api/Detectors.cs)

<details>
<summary><code>Task DeleteDetector(DeleteDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the detector. Before deleting a detector, you must first delete all detector versions and rule versions associated with the detector. When you delete a detector, Amazon Fraud Detector permanently deletes the detector and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Detectors.DeleteDetector(new DeleteDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorDetectorsApi.AwsHawksNestServiceFacadeDeleteDetector,
    });
}
catch (ApiException<DeleteDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDetectorOperationRequest](src/AmazonFraudDetector/Requests/Detectors/DeleteDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteDetectorError](src/AmazonFraudDetector/Errors/DeleteDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDetector(DescribeDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all versions for a specified detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Detectors.DescribeDetector(new DescribeDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeDetector.AwsHawksNestServiceFacadeDescribeDetector,
    });
}
catch (ApiException<DescribeDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDetectorOperationRequest](src/AmazonFraudDetector/Requests/Detectors/DescribeDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DescribeDetectorError](src/AmazonFraudDetector/Errors/DescribeDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDetectors(GetDetectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all detectors or a single detector if a detectorId is specified. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 10 records per page. If you provide a maxResults, the value must be between 5 and 10. To get the next page results, provide the pagination token from the GetDetectorsResponse as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Detectors.GetDetectors(new GetDetectorsOperationRequest
    {
        XAmzTarget = XAmzTargetGetDetectors.AwsHawksNestServiceFacadeGetDetectors,
    });
}
catch (ApiException<GetDetectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDetectorsOperationRequest](src/AmazonFraudDetector/Requests/Detectors/GetDetectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetDetectorsError](src/AmazonFraudDetector/Errors/GetDetectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutDetector(PutDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates a detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Detectors.PutDetector(new PutDetectorOperationRequest
    {
        XAmzTarget = XAmzTargetPutDetector.AwsHawksNestServiceFacadePutDetector,
    });
}
catch (ApiException<PutDetectorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutDetectorOperationRequest](src/AmazonFraudDetector/Requests/Detectors/PutDetectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutDetectorError](src/AmazonFraudDetector/Errors/PutDetectorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EntityTypeApi

> Source: [EntityTypeApi](src/AmazonFraudDetector/Api/EntityTypeApi.cs)

<details>
<summary><code>Task DeleteEntityType(DeleteEntityTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an entity type. You cannot delete an entity type that is included in an event type. When you delete an entity type, Amazon Fraud Detector permanently deletes that entity type and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EntityTypeApi.DeleteEntityType(new DeleteEntityTypeOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorEntityTypeApi.AwsHawksNestServiceFacadeDeleteEntityType,
    });
}
catch (ApiException<DeleteEntityTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEntityTypeOperationRequest](src/AmazonFraudDetector/Requests/EntityTypeApi/DeleteEntityTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteEntityTypeError](src/AmazonFraudDetector/Errors/DeleteEntityTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEntityTypes(GetEntityTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all entity types or a specific entity type if a name is specified. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 10 records per page. If you provide a maxResults, the value must be between 5 and 10. To get the next page results, provide the pagination token from the GetEntityTypesResponse as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EntityTypeApi.GetEntityTypes(new GetEntityTypesOperationRequest
    {
        XAmzTarget = XAmzTargetGetEntityTypes.AwsHawksNestServiceFacadeGetEntityTypes,
    });
}
catch (ApiException<GetEntityTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEntityTypesOperationRequest](src/AmazonFraudDetector/Requests/EntityTypeApi/GetEntityTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetEntityTypesError](src/AmazonFraudDetector/Errors/GetEntityTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutEntityType(PutEntityTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an entity type. An entity represents who is performing the event. As part of a fraud prediction, you pass the entity ID to indicate the specific entity who performed the event. An entity type classifies the entity. Example classifications include customer, merchant, or account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EntityTypeApi.PutEntityType(new PutEntityTypeOperationRequest
    {
        XAmzTarget = XAmzTargetPutEntityType.AwsHawksNestServiceFacadePutEntityType,
    });
}
catch (ApiException<PutEntityTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEntityTypeOperationRequest](src/AmazonFraudDetector/Requests/EntityTypeApi/PutEntityTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutEntityTypeError](src/AmazonFraudDetector/Errors/PutEntityTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventApi

> Source: [EventApi](src/AmazonFraudDetector/Api/EventApi.cs)

<details>
<summary><code>Task DeleteEvent(DeleteEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified event. When you delete an event, Amazon Fraud Detector permanently deletes that event and the event data is no longer stored in Amazon Fraud Detector. If deleteAuditHistory is True, event data is available through search for up to 30 seconds after the delete operation is completed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventApi.DeleteEvent(new DeleteEventOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorEventApi.AwsHawksNestServiceFacadeDeleteEvent,
    });
}
catch (ApiException<DeleteEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventOperationRequest](src/AmazonFraudDetector/Requests/EventApi/DeleteEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteEventError](src/AmazonFraudDetector/Errors/DeleteEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventsByEventType(DeleteEventsByEventTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes all events of a particular event type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventApi.DeleteEventsByEventType(new DeleteEventsByEventTypeOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteEventsByEventType.AwsHawksNestServiceFacadeDeleteEventsByEventType,
    });
}
catch (ApiException<DeleteEventsByEventTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventsByEventTypeOperationRequest](src/AmazonFraudDetector/Requests/EventApi/DeleteEventsByEventTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteEventsByEventTypeError](src/AmazonFraudDetector/Errors/DeleteEventsByEventTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEvent(GetEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details of events stored with Amazon Fraud Detector. This action does not retrieve prediction results.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventApi.GetEvent(new GetEventOperationRequest
    {
        XAmzTarget = XAmzTargetGetEvent.AwsHawksNestServiceFacadeGetEvent,
    });
}
catch (ApiException<GetEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventOperationRequest](src/AmazonFraudDetector/Requests/EventApi/GetEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetEventError](src/AmazonFraudDetector/Errors/GetEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SendEvent(SendEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stores events in Amazon Fraud Detector without generating fraud predictions for those events. For example, you can use SendEvent to upload a historical dataset, which you can then later use to train a model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventApi.SendEvent(new SendEventOperationRequest
    {
        XAmzTarget = XAmzTargetSendEvent.AwsHawksNestServiceFacadeSendEvent,
    });
}
catch (ApiException<SendEventError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendEventOperationRequest](src/AmazonFraudDetector/Requests/EventApi/SendEventOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[SendEventError](src/AmazonFraudDetector/Errors/SendEventError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventTypes

> Source: [EventTypes](src/AmazonFraudDetector/Api/EventTypes.cs)

<details>
<summary><code>Task DeleteEventType(DeleteEventTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an event type. You cannot delete an event type that is used in a detector or a model. When you delete an event type, Amazon Fraud Detector permanently deletes that event type and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventTypes.DeleteEventType(new DeleteEventTypeOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorEventTypesApi.AwsHawksNestServiceFacadeDeleteEventType,
    });
}
catch (ApiException<DeleteEventTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventTypeOperationRequest](src/AmazonFraudDetector/Requests/EventTypes/DeleteEventTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteEventTypeError](src/AmazonFraudDetector/Errors/DeleteEventTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEventTypes(GetEventTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all event types or a specific event type if name is provided. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 10 records per page. If you provide a maxResults, the value must be between 5 and 10. To get the next page results, provide the pagination token from the GetEventTypesResponse as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventTypes.GetEventTypes(new GetEventTypesOperationRequest
    {
        XAmzTarget = XAmzTargetGetEventTypes.AwsHawksNestServiceFacadeGetEventTypes,
    });
}
catch (ApiException<GetEventTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventTypesOperationRequest](src/AmazonFraudDetector/Requests/EventTypes/GetEventTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetEventTypesError](src/AmazonFraudDetector/Errors/GetEventTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutEventType(PutEventTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an event type. An event is a business activity that is evaluated for fraud risk. With Amazon Fraud Detector, you generate fraud predictions for events. An event type defines the structure for an event sent to Amazon Fraud Detector. This includes the variables sent as part of the event, the entity performing the event (such as a customer), and the labels that classify the event. Example event types include online payment transactions, account registrations, and authentications.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventTypes.PutEventType(new PutEventTypeOperationRequest
    {
        XAmzTarget = XAmzTargetPutEventType.AwsHawksNestServiceFacadePutEventType,
    });
}
catch (ApiException<PutEventTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEventTypeOperationRequest](src/AmazonFraudDetector/Requests/EventTypes/PutEventTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutEventTypeError](src/AmazonFraudDetector/Errors/PutEventTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ExternalModelApi

> Source: [ExternalModelApi](src/AmazonFraudDetector/Api/ExternalModelApi.cs)

<details>
<summary><code>Task DeleteExternalModel(DeleteExternalModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a SageMaker model from Amazon Fraud Detector. You can remove an Amazon SageMaker model if it is not associated with a detector version. Removing a SageMaker model disconnects it from Amazon Fraud Detector, but the model remains available in SageMaker.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExternalModelApi.DeleteExternalModel(new DeleteExternalModelOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorExternalModelApi.AwsHawksNestServiceFacadeDeleteExternalModel,
    });
}
catch (ApiException<DeleteExternalModelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteExternalModelOperationRequest](src/AmazonFraudDetector/Requests/ExternalModelApi/DeleteExternalModelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteExternalModelError](src/AmazonFraudDetector/Errors/DeleteExternalModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetExternalModels(GetExternalModelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details for one or more Amazon SageMaker models that have been imported into the service. This is a paginated API. If you provide a null maxResults, this actions retrieves a maximum of 10 records per page. If you provide a maxResults, the value must be between 5 and 10. To get the next page results, provide the pagination token from the GetExternalModelsResult as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExternalModelApi.GetExternalModels(new GetExternalModelsOperationRequest
    {
        XAmzTarget = XAmzTargetGetExternalModels.AwsHawksNestServiceFacadeGetExternalModels,
    });
}
catch (ApiException<GetExternalModelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetExternalModelsOperationRequest](src/AmazonFraudDetector/Requests/ExternalModelApi/GetExternalModelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetExternalModelsError](src/AmazonFraudDetector/Errors/GetExternalModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutExternalModel(PutExternalModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an Amazon SageMaker model endpoint. You can also use this action to update the configuration of the model endpoint, including the IAM role and/or the mapped variables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ExternalModelApi.PutExternalModel(new PutExternalModelOperationRequest
    {
        XAmzTarget = XAmzTargetPutExternalModel.AwsHawksNestServiceFacadePutExternalModel,
    });
}
catch (ApiException<PutExternalModelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutExternalModelOperationRequest](src/AmazonFraudDetector/Requests/ExternalModelApi/PutExternalModelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutExternalModelError](src/AmazonFraudDetector/Errors/PutExternalModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Labels

> Source: [Labels](src/AmazonFraudDetector/Api/Labels.cs)

<details>
<summary><code>Task DeleteLabel(DeleteLabelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a label. You cannot delete labels that are included in an event type in Amazon Fraud Detector. You cannot delete a label assigned to an event ID. You must first delete the relevant event ID. When you delete a label, Amazon Fraud Detector permanently deletes that label and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Labels.DeleteLabel(new DeleteLabelOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorLabelsApi.AwsHawksNestServiceFacadeDeleteLabel,
    });
}
catch (ApiException<DeleteLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLabelOperationRequest](src/AmazonFraudDetector/Requests/Labels/DeleteLabelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteLabelError](src/AmazonFraudDetector/Errors/DeleteLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLabels(GetLabelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all labels or a specific label if name is provided. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 50 records per page. If you provide a maxResults, the value must be between 10 and 50. To get the next page results, provide the pagination token from the GetGetLabelsResponse as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Labels.GetLabels(new GetLabelsOperationRequest
    {
        XAmzTarget = XAmzTargetGetLabels.AwsHawksNestServiceFacadeGetLabels,
    });
}
catch (ApiException<GetLabelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLabelsOperationRequest](src/AmazonFraudDetector/Requests/Labels/GetLabelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetLabelsError](src/AmazonFraudDetector/Errors/GetLabelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutLabel(PutLabelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates label. A label classifies an event as fraudulent or legitimate. Labels are associated with event types and used to train supervised machine learning models in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Labels.PutLabel(new PutLabelOperationRequest
    {
        XAmzTarget = XAmzTargetPutLabel.AwsHawksNestServiceFacadePutLabel,
    });
}
catch (ApiException<PutLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutLabelOperationRequest](src/AmazonFraudDetector/Requests/Labels/PutLabelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutLabelError](src/AmazonFraudDetector/Errors/PutLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListApi

> Source: [ListApi](src/AmazonFraudDetector/Api/ListApi.cs)

<details>
<summary><code>Task CreateList(CreateListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a list. List is a set of input data for a variable in your event dataset. You use the input data in a rule that's associated with your detector. For more information, see Lists.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ListApi.CreateList(new CreateListOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorListApi.AwsHawksNestServiceFacadeCreateList,
    });
}
catch (ApiException<CreateListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateListOperationRequest](src/AmazonFraudDetector/Requests/ListApi/CreateListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateListError](src/AmazonFraudDetector/Errors/CreateListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteList(DeleteListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the list, provided it is not used in a rule. When you delete a list, Amazon Fraud Detector permanently deletes that list and the elements in the list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ListApi.DeleteList(new DeleteListOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteList.AwsHawksNestServiceFacadeDeleteList,
    });
}
catch (ApiException<DeleteListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteListOperationRequest](src/AmazonFraudDetector/Requests/ListApi/DeleteListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteListError](src/AmazonFraudDetector/Errors/DeleteListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateList(UpdateListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ListApi.UpdateList(new UpdateListOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateList.AwsHawksNestServiceFacadeUpdateList,
    });
}
catch (ApiException<UpdateListError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateListOperationRequest](src/AmazonFraudDetector/Requests/ListApi/UpdateListOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateListError](src/AmazonFraudDetector/Errors/UpdateListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ModelVersionApi

> Source: [ModelVersionApi](src/AmazonFraudDetector/Api/ModelVersionApi.cs)

<details>
<summary><code>Task CreateModelVersion(CreateModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a version of the model using the specified model type and model id.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelVersionApi.CreateModelVersion(new CreateModelVersionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorModelVersionApi.AwsHawksNestServiceFacadeCreateModelVersion,
    });
}
catch (ApiException<CreateModelVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelVersionOperationRequest](src/AmazonFraudDetector/Requests/ModelVersionApi/CreateModelVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateModelVersionError](src/AmazonFraudDetector/Errors/CreateModelVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteModelVersion(DeleteModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a model version. You can delete models and model versions in Amazon Fraud Detector, provided that they are not associated with a detector version. When you delete a model version, Amazon Fraud Detector permanently deletes that model version and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelVersionApi.DeleteModelVersion(new DeleteModelVersionOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteModelVersion.AwsHawksNestServiceFacadeDeleteModelVersion,
    });
}
catch (ApiException<DeleteModelVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteModelVersionOperationRequest](src/AmazonFraudDetector/Requests/ModelVersionApi/DeleteModelVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteModelVersionError](src/AmazonFraudDetector/Errors/DeleteModelVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeModelVersions(DescribeModelVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all of the model versions for the specified model type or for the specified model type and model ID. You can also get details for a single, specified model version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelVersionApi.DescribeModelVersions(new DescribeModelVersionsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeModelVersions.AwsHawksNestServiceFacadeDescribeModelVersions,
    });
}
catch (ApiException<DescribeModelVersionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeModelVersionsOperationRequest](src/AmazonFraudDetector/Requests/ModelVersionApi/DescribeModelVersionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DescribeModelVersionsError](src/AmazonFraudDetector/Errors/DescribeModelVersionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetModelVersion(GetModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the details of the specified model version.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelVersionApi.GetModelVersion(new GetModelVersionOperationRequest
    {
        XAmzTarget = XAmzTargetGetModelVersion.AwsHawksNestServiceFacadeGetModelVersion,
    });
}
catch (ApiException<GetModelVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelVersionOperationRequest](src/AmazonFraudDetector/Requests/ModelVersionApi/GetModelVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetModelVersionError](src/AmazonFraudDetector/Errors/GetModelVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateModelVersion(UpdateModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a model version. Updating a model version retrains an existing model version using updated training data and produces a new minor version of the model. You can update the training data set location and data access role attributes using this action. This action creates and trains a new minor version of the model, for example version 1.01, 1.02, 1.03.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelVersionApi.UpdateModelVersion(new UpdateModelVersionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateModelVersion.AwsHawksNestServiceFacadeUpdateModelVersion,
    });
}
catch (ApiException<UpdateModelVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateModelVersionOperationRequest](src/AmazonFraudDetector/Requests/ModelVersionApi/UpdateModelVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateModelVersionError](src/AmazonFraudDetector/Errors/UpdateModelVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ModelsApi

> Source: [ModelsApi](src/AmazonFraudDetector/Api/ModelsApi.cs)

<details>
<summary><code>Task CreateModel(CreateModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a model using the specified model type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelsApi.CreateModel(new CreateModelOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorModelsApi.AwsHawksNestServiceFacadeCreateModel,
    });
}
catch (ApiException<CreateModelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateModelOperationRequest](src/AmazonFraudDetector/Requests/ModelsApi/CreateModelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateModelError](src/AmazonFraudDetector/Errors/CreateModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteModel(DeleteModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a model. You can delete models and model versions in Amazon Fraud Detector, provided that they are not associated with a detector version. When you delete a model, Amazon Fraud Detector permanently deletes that model and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelsApi.DeleteModel(new DeleteModelOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteModel.AwsHawksNestServiceFacadeDeleteModel,
    });
}
catch (ApiException<DeleteModelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteModelOperationRequest](src/AmazonFraudDetector/Requests/ModelsApi/DeleteModelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteModelError](src/AmazonFraudDetector/Errors/DeleteModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetModels(GetModelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets one or more models. Gets all models for the Amazon Web Services account if no model type and no model id provided. Gets all models for the Amazon Web Services account and model type, if the model type is specified but model id is not provided. Gets a specific model if (model type, model id) tuple is specified. This is a paginated API. If you provide a null maxResults, this action retrieves a maximum of 10 records per page. If you provide a maxResults, the value must be between 1 and 10. To get the next page results, provide the pagination token from the response as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelsApi.GetModels(new GetModelsOperationRequest
    {
        XAmzTarget = XAmzTargetGetModels.AwsHawksNestServiceFacadeGetModels,
    });
}
catch (ApiException<GetModelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetModelsOperationRequest](src/AmazonFraudDetector/Requests/ModelsApi/GetModelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetModelsError](src/AmazonFraudDetector/Errors/GetModelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateModel(UpdateModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates model description.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ModelsApi.UpdateModel(new UpdateModelOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateModel.AwsHawksNestServiceFacadeUpdateModel,
    });
}
catch (ApiException<UpdateModelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateModelOperationRequest](src/AmazonFraudDetector/Requests/ModelsApi/UpdateModelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateModelError](src/AmazonFraudDetector/Errors/UpdateModelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonFraudDetector/Api/Operations.cs)

<details>
<summary><code>Task GetDeleteEventsByEventTypeStatus(GetDeleteEventsByEventTypeStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the status of a DeleteEventsByEventType action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetDeleteEventsByEventTypeStatus(new GetDeleteEventsByEventTypeStatusOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorOperationsApi.AwsHawksNestServiceFacadeGetDeleteEventsByEventTypeStatus,
    });
}
catch (ApiException<GetDeleteEventsByEventTypeStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeleteEventsByEventTypeStatusOperationRequest](src/AmazonFraudDetector/Requests/Operations/GetDeleteEventsByEventTypeStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetDeleteEventsByEventTypeStatusError](src/AmazonFraudDetector/Errors/GetDeleteEventsByEventTypeStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEventPredictionMetadata(GetEventPredictionMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details of the past fraud predictions for the specified event ID, event type, detector ID, and detector version ID that was generated in the specified time period.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetEventPredictionMetadata(new GetEventPredictionMetadataOperationRequest
    {
        XAmzTarget = XAmzTargetGetEventPredictionMetadata.AwsHawksNestServiceFacadeGetEventPredictionMetadata,
    });
}
catch (ApiException<GetEventPredictionMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventPredictionMetadataOperationRequest](src/AmazonFraudDetector/Requests/Operations/GetEventPredictionMetadataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetEventPredictionMetadataError](src/AmazonFraudDetector/Errors/GetEventPredictionMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetKmsEncryptionKey(GetKmsEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the encryption key if a KMS key has been specified to be used to encrypt content in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetKmsEncryptionKey(new GetKmsEncryptionKeyRequest
    {
        XAmzTarget = XAmzTargetGetKmsEncryptionKey.AwsHawksNestServiceFacadeGetKmsEncryptionKey,
    });
}
catch (ApiException<GetKmsEncryptionKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetKmsEncryptionKeyRequest](src/AmazonFraudDetector/Requests/Operations/GetKmsEncryptionKeyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetKmsEncryptionKeyError](src/AmazonFraudDetector/Errors/GetKmsEncryptionKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetListElements(GetListElementsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all the elements in the specified list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetListElements(new GetListElementsOperationRequest
    {
        XAmzTarget = XAmzTargetGetListElements.AwsHawksNestServiceFacadeGetListElements,
    });
}
catch (ApiException<GetListElementsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListElementsOperationRequest](src/AmazonFraudDetector/Requests/Operations/GetListElementsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetListElementsError](src/AmazonFraudDetector/Errors/GetListElementsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetListsMetadata(GetListsMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the metadata of either all the lists under the account or the specified list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetListsMetadata(new GetListsMetadataOperationRequest
    {
        XAmzTarget = XAmzTargetGetListsMetadata.AwsHawksNestServiceFacadeGetListsMetadata,
    });
}
catch (ApiException<GetListsMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListsMetadataOperationRequest](src/AmazonFraudDetector/Requests/Operations/GetListsMetadataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetListsMetadataError](src/AmazonFraudDetector/Errors/GetListsMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEventPredictions(ListEventPredictionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of past predictions. The list can be filtered by detector ID, detector version ID, event ID, event type, or by specifying a time period. If filter is not specified, the most recent prediction is returned. For example, the following filter lists all past predictions for xyz event type - { "eventType":{ "value": "xyz" }” } This is a paginated API. If you provide a null maxResults, this action will retrieve a maximum of 10 records per page. If you provide a maxResults, the value must be between 50 and 100. To get the next page results, provide the nextToken from the response as part of your request. A null nextToken fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListEventPredictions(new ListEventPredictionsOperationRequest
    {
        XAmzTarget = XAmzTargetListEventPredictions.AwsHawksNestServiceFacadeListEventPredictions,
    });
}
catch (ApiException<ListEventPredictionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventPredictionsOperationRequest](src/AmazonFraudDetector/Requests/Operations/ListEventPredictionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[ListEventPredictionsError](src/AmazonFraudDetector/Errors/ListEventPredictionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutKmsEncryptionKey(PutKmsEncryptionKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specifies the KMS key to be used to encrypt content in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutKmsEncryptionKey(new PutKmsEncryptionKeyOperationRequest
    {
        XAmzTarget = XAmzTargetPutKmsEncryptionKey.AwsHawksNestServiceFacadePutKmsEncryptionKey,
    });
}
catch (ApiException<PutKmsEncryptionKeyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutKmsEncryptionKeyOperationRequest](src/AmazonFraudDetector/Requests/Operations/PutKmsEncryptionKeyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutKmsEncryptionKeyError](src/AmazonFraudDetector/Errors/PutKmsEncryptionKeyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns tags to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.AwsHawksNestServiceFacadeTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonFraudDetector/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonFraudDetector/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AwsHawksNestServiceFacadeUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonFraudDetector/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonFraudDetector/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDetectorVersionMetadata(UpdateDetectorVersionMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the detector version's description. You can update the metadata for any detector version (DRAFT, ACTIVE, or INACTIVE).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateDetectorVersionMetadata(new UpdateDetectorVersionMetadataOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDetectorVersionMetadata.AwsHawksNestServiceFacadeUpdateDetectorVersionMetadata,
    });
}
catch (ApiException<UpdateDetectorVersionMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDetectorVersionMetadataOperationRequest](src/AmazonFraudDetector/Requests/Operations/UpdateDetectorVersionMetadataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateDetectorVersionMetadataError](src/AmazonFraudDetector/Errors/UpdateDetectorVersionMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDetectorVersionStatus(UpdateDetectorVersionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the detector version’s status. You can perform the following promotions or demotions using UpdateDetectorVersionStatus: DRAFT to ACTIVE, ACTIVE to INACTIVE, and INACTIVE to ACTIVE.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateDetectorVersionStatus(new UpdateDetectorVersionStatusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDetectorVersionStatus.AwsHawksNestServiceFacadeUpdateDetectorVersionStatus,
    });
}
catch (ApiException<UpdateDetectorVersionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDetectorVersionStatusOperationRequest](src/AmazonFraudDetector/Requests/Operations/UpdateDetectorVersionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateDetectorVersionStatusError](src/AmazonFraudDetector/Errors/UpdateDetectorVersionStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEventLabel(UpdateEventLabelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified event with a new label.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateEventLabel(new UpdateEventLabelOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEventLabel.AwsHawksNestServiceFacadeUpdateEventLabel,
    });
}
catch (ApiException<UpdateEventLabelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventLabelOperationRequest](src/AmazonFraudDetector/Requests/Operations/UpdateEventLabelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateEventLabelError](src/AmazonFraudDetector/Errors/UpdateEventLabelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateModelVersionStatus(UpdateModelVersionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a model version. You can perform the following status updates: Change the TRAINING_IN_PROGRESS status to TRAINING_CANCELLED. Change the TRAINING_COMPLETE status to ACTIVE. Change ACTIVE to INACTIVE.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateModelVersionStatus(new UpdateModelVersionStatusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateModelVersionStatus.AwsHawksNestServiceFacadeUpdateModelVersionStatus,
    });
}
catch (ApiException<UpdateModelVersionStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateModelVersionStatusOperationRequest](src/AmazonFraudDetector/Requests/Operations/UpdateModelVersionStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateModelVersionStatusError](src/AmazonFraudDetector/Errors/UpdateModelVersionStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRuleMetadata(UpdateRuleMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a rule's metadata. The description attribute can be updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateRuleMetadata(new UpdateRuleMetadataOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateRuleMetadata.AwsHawksNestServiceFacadeUpdateRuleMetadata,
    });
}
catch (ApiException<UpdateRuleMetadataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRuleMetadataOperationRequest](src/AmazonFraudDetector/Requests/Operations/UpdateRuleMetadataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateRuleMetadataError](src/AmazonFraudDetector/Errors/UpdateRuleMetadataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateRuleVersion(UpdateRuleVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a rule version resulting in a new rule version. Updates a rule version resulting in a new rule version (version 1, 2, 3 ...).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateRuleVersion(new UpdateRuleVersionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateRuleVersion.AwsHawksNestServiceFacadeUpdateRuleVersion,
    });
}
catch (ApiException<UpdateRuleVersionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRuleVersionOperationRequest](src/AmazonFraudDetector/Requests/Operations/UpdateRuleVersionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateRuleVersionError](src/AmazonFraudDetector/Errors/UpdateRuleVersionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## OutcomeApi

> Source: [OutcomeApi](src/AmazonFraudDetector/Api/OutcomeApi.cs)

<details>
<summary><code>Task DeleteOutcome(DeleteOutcomeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an outcome. You cannot delete an outcome that is used in a rule version. When you delete an outcome, Amazon Fraud Detector permanently deletes that outcome and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OutcomeApi.DeleteOutcome(new DeleteOutcomeOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorOutcomeApi.AwsHawksNestServiceFacadeDeleteOutcome,
    });
}
catch (ApiException<DeleteOutcomeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteOutcomeOperationRequest](src/AmazonFraudDetector/Requests/OutcomeApi/DeleteOutcomeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteOutcomeError](src/AmazonFraudDetector/Errors/DeleteOutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOutcomes(GetOutcomesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets one or more outcomes. This is a paginated API. If you provide a null maxResults, this actions retrieves a maximum of 100 records per page. If you provide a maxResults, the value must be between 50 and 100. To get the next page results, provide the pagination token from the GetOutcomesResult as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OutcomeApi.GetOutcomes(new GetOutcomesOperationRequest
    {
        XAmzTarget = XAmzTargetGetOutcomes.AwsHawksNestServiceFacadeGetOutcomes,
    });
}
catch (ApiException<GetOutcomesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOutcomesOperationRequest](src/AmazonFraudDetector/Requests/OutcomeApi/GetOutcomesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetOutcomesError](src/AmazonFraudDetector/Errors/GetOutcomesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutOutcome(PutOutcomeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates an outcome.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.OutcomeApi.PutOutcome(new PutOutcomeOperationRequest
    {
        XAmzTarget = XAmzTargetPutOutcome.AwsHawksNestServiceFacadePutOutcome,
    });
}
catch (ApiException<PutOutcomeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutOutcomeOperationRequest](src/AmazonFraudDetector/Requests/OutcomeApi/PutOutcomeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[PutOutcomeError](src/AmazonFraudDetector/Errors/PutOutcomeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Predictions

> Source: [Predictions](src/AmazonFraudDetector/Api/Predictions.cs)

<details>
<summary><code>Task GetEventPrediction(GetEventPredictionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Evaluates an event against a detector version. If a version ID is not provided, the detector’s (ACTIVE) version is used.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Predictions.GetEventPrediction(new GetEventPredictionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorPredictionsApi.AwsHawksNestServiceFacadeGetEventPrediction,
    });
}
catch (ApiException<GetEventPredictionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventPredictionOperationRequest](src/AmazonFraudDetector/Requests/Predictions/GetEventPredictionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetEventPredictionError](src/AmazonFraudDetector/Errors/GetEventPredictionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rules

> Source: [Rules](src/AmazonFraudDetector/Api/Rules.cs)

<details>
<summary><code>Task CreateRule(CreateRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a rule for use with the specified detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.CreateRule(new CreateRuleOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorRulesApi.AwsHawksNestServiceFacadeCreateRule,
    });
}
catch (ApiException<CreateRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateRuleOperationRequest](src/AmazonFraudDetector/Requests/Rules/CreateRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateRuleError](src/AmazonFraudDetector/Errors/CreateRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteRule(DeleteRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the rule. You cannot delete a rule if it is used by an ACTIVE or INACTIVE detector version. When you delete a rule, Amazon Fraud Detector permanently deletes that rule and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.DeleteRule(new DeleteRuleOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteRule.AwsHawksNestServiceFacadeDeleteRule,
    });
}
catch (ApiException<DeleteRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRuleOperationRequest](src/AmazonFraudDetector/Requests/Rules/DeleteRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteRuleError](src/AmazonFraudDetector/Errors/DeleteRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRules(GetRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get all rules for a detector (paginated) if ruleId and ruleVersion are not specified. Gets all rules for the detector and the ruleId if present (paginated). Gets a specific rule if both the ruleId and the ruleVersion are specified. This is a paginated API. Providing null maxResults results in retrieving maximum of 100 records per page. If you provide maxResults the value must be between 50 and 100. To get the next page result, a provide a pagination token from GetRulesResult as part of your request. Null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.GetRules(new GetRulesOperationRequest
    {
        XAmzTarget = XAmzTargetGetRules.AwsHawksNestServiceFacadeGetRules,
    });
}
catch (ApiException<GetRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRulesOperationRequest](src/AmazonFraudDetector/Requests/Rules/GetRulesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetRulesError](src/AmazonFraudDetector/Errors/GetRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonFraudDetector/Api/Tags.cs)

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags associated with the resource. This is a paginated API. To get the next page results, provide the pagination token from the response as part of your request. A null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorTagsApi.AwsHawksNestServiceFacadeListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonFraudDetector/Requests/Tags/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonFraudDetector/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns tags to a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tags.TagResource2(new TagResource2Request
    {
        XAmzTarget = XAmzTargetTagResource.AwsHawksNestServiceFacadeTagResource,
    });
}
catch (ApiException<TagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource2Request](src/AmazonFraudDetector/Requests/Tags/TagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[TagResource2Error](src/AmazonFraudDetector/Errors/TagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## VariableApi

> Source: [VariableApi](src/AmazonFraudDetector/Api/VariableApi.cs)

<details>
<summary><code>Task BatchCreateVariable(BatchCreateVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a batch of variables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VariableApi.BatchCreateVariable(new BatchCreateVariableOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonFraudDetectorVariableApi.AwsHawksNestServiceFacadeBatchCreateVariable,
    });
}
catch (ApiException<BatchCreateVariableApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchCreateVariableOperationRequest](src/AmazonFraudDetector/Requests/VariableApi/BatchCreateVariableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[BatchCreateVariableApiError](src/AmazonFraudDetector/Errors/BatchCreateVariableApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchGetVariable(BatchGetVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a batch of variables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VariableApi.BatchGetVariable(new BatchGetVariableOperationRequest
    {
        XAmzTarget = XAmzTargetBatchGetVariable.AwsHawksNestServiceFacadeBatchGetVariable,
    });
}
catch (ApiException<BatchGetVariableApiError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchGetVariableOperationRequest](src/AmazonFraudDetector/Requests/VariableApi/BatchGetVariableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[BatchGetVariableApiError](src/AmazonFraudDetector/Errors/BatchGetVariableApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateVariable(CreateVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a variable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VariableApi.CreateVariable(new CreateVariableOperationRequest
    {
        XAmzTarget = XAmzTargetCreateVariable.AwsHawksNestServiceFacadeCreateVariable,
    });
}
catch (ApiException<CreateVariableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateVariableOperationRequest](src/AmazonFraudDetector/Requests/VariableApi/CreateVariableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[CreateVariableError](src/AmazonFraudDetector/Errors/CreateVariableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteVariable(DeleteVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a variable. You can't delete variables that are included in an event type in Amazon Fraud Detector. Amazon Fraud Detector automatically deletes model output variables and SageMaker model output variables when you delete the model. You can't delete these variables manually. When you delete a variable, Amazon Fraud Detector permanently deletes that variable and the data is no longer stored in Amazon Fraud Detector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VariableApi.DeleteVariable(new DeleteVariableOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteVariable.AwsHawksNestServiceFacadeDeleteVariable,
    });
}
catch (ApiException<DeleteVariableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteVariableOperationRequest](src/AmazonFraudDetector/Requests/VariableApi/DeleteVariableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[DeleteVariableError](src/AmazonFraudDetector/Errors/DeleteVariableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetVariables(GetVariablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets all of the variables or the specific variable. This is a paginated API. Providing null maxSizePerPage results in retrieving maximum of 100 records per page. If you provide maxSizePerPage the value must be between 50 and 100. To get the next page result, a provide a pagination token from GetVariablesResult as part of your request. Null pagination token fetches the records from the beginning.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VariableApi.GetVariables(new GetVariablesOperationRequest
    {
        XAmzTarget = XAmzTargetGetVariables.AwsHawksNestServiceFacadeGetVariables,
    });
}
catch (ApiException<GetVariablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetVariablesOperationRequest](src/AmazonFraudDetector/Requests/VariableApi/GetVariablesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[GetVariablesError](src/AmazonFraudDetector/Errors/GetVariablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateVariable(UpdateVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a variable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.VariableApi.UpdateVariable(new UpdateVariableOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateVariable.AwsHawksNestServiceFacadeUpdateVariable,
    });
}
catch (ApiException<UpdateVariableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateVariableOperationRequest](src/AmazonFraudDetector/Requests/VariableApi/UpdateVariableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonFraudDetector/Core/Exceptions/ApiException.cs)&lt;[UpdateVariableError](src/AmazonFraudDetector/Errors/UpdateVariableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

