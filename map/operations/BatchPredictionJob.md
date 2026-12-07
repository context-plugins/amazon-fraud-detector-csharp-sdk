<!-- Generated file — do not edit; regenerated with the SDK. -->

# BatchPredictionJob — operations

Accessor: `client.BatchPredictionJob` · Source: `src/AmazonFraudDetector/Api/BatchPredictionJob.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelBatchPredictionJob

- **Auth**: `options.Sigv4`
- **Signature**: `CancelBatchPredictionJob(CancelBatchPredictionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelBatchPredictionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelBatchPredictionJobOperationRequest` | `src/AmazonFraudDetector/Requests/BatchPredictionJob/CancelBatchPredictionJobOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorBatchPredictionJobApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorBatchPredictionJobApi.cs` |
| `CancelBatchPredictionJobError` | `src/AmazonFraudDetector/Errors/CancelBatchPredictionJobError.cs` |

### CreateBatchPredictionJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBatchPredictionJob(CreateBatchPredictionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateBatchPredictionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBatchPredictionJobOperationRequest` | `src/AmazonFraudDetector/Requests/BatchPredictionJob/CreateBatchPredictionJobOperationRequest.cs` |
| `XAmzTargetCreateBatchPredictionJob` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetCreateBatchPredictionJob.cs` |
| `CreateBatchPredictionJobError` | `src/AmazonFraudDetector/Errors/CreateBatchPredictionJobError.cs` |

### DeleteBatchPredictionJob

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBatchPredictionJob(DeleteBatchPredictionJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteBatchPredictionJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBatchPredictionJobOperationRequest` | `src/AmazonFraudDetector/Requests/BatchPredictionJob/DeleteBatchPredictionJobOperationRequest.cs` |
| `XAmzTargetDeleteBatchPredictionJob` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteBatchPredictionJob.cs` |
| `DeleteBatchPredictionJobError` | `src/AmazonFraudDetector/Errors/DeleteBatchPredictionJobError.cs` |

### GetBatchPredictionJobs

- **Auth**: `options.Sigv4`
- **Signature**: `GetBatchPredictionJobs(GetBatchPredictionJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetBatchPredictionJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchPredictionJobsOperationRequest` | `src/AmazonFraudDetector/Requests/BatchPredictionJob/GetBatchPredictionJobsOperationRequest.cs` |
| `XAmzTargetGetBatchPredictionJobs` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetBatchPredictionJobs.cs` |
| `GetBatchPredictionJobsError` | `src/AmazonFraudDetector/Errors/GetBatchPredictionJobsError.cs` |

