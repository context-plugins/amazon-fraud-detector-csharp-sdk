<!-- Generated file — do not edit; regenerated with the SDK. -->

# BatchImportJob — operations

Accessor: `client.BatchImportJob` · Source: `src/AmazonFraudDetector/Api/BatchImportJob.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelBatchImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `CancelBatchImportJob(CancelBatchImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelBatchImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelBatchImportJobOperationRequest` | `src/AmazonFraudDetector/Requests/BatchImportJob/CancelBatchImportJobOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonFraudDetector/Models/Enums/XAmzTarget.cs` |
| `CancelBatchImportJobError` | `src/AmazonFraudDetector/Errors/CancelBatchImportJobError.cs` |

### CreateBatchImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `CreateBatchImportJob(CreateBatchImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateBatchImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBatchImportJobOperationRequest` | `src/AmazonFraudDetector/Requests/BatchImportJob/CreateBatchImportJobOperationRequest.cs` |
| `XAmzTargetCreateBatchImportJob` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetCreateBatchImportJob.cs` |
| `CreateBatchImportJobError` | `src/AmazonFraudDetector/Errors/CreateBatchImportJobError.cs` |

### DeleteBatchImportJob

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteBatchImportJob(DeleteBatchImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteBatchImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteBatchImportJobOperationRequest` | `src/AmazonFraudDetector/Requests/BatchImportJob/DeleteBatchImportJobOperationRequest.cs` |
| `XAmzTargetDeleteBatchImportJob` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteBatchImportJob.cs` |
| `DeleteBatchImportJobError` | `src/AmazonFraudDetector/Errors/DeleteBatchImportJobError.cs` |

### GetBatchImportJobs

- **Auth**: `options.Sigv4`
- **Signature**: `GetBatchImportJobs(GetBatchImportJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetBatchImportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBatchImportJobsOperationRequest` | `src/AmazonFraudDetector/Requests/BatchImportJob/GetBatchImportJobsOperationRequest.cs` |
| `XAmzTargetGetBatchImportJobs` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetBatchImportJobs.cs` |
| `GetBatchImportJobsError` | `src/AmazonFraudDetector/Errors/GetBatchImportJobsError.cs` |

