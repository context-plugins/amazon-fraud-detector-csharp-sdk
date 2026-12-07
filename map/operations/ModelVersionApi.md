<!-- Generated file — do not edit; regenerated with the SDK. -->

# ModelVersionApi — operations

Accessor: `client.ModelVersionApi` · Source: `src/AmazonFraudDetector/Api/ModelVersionApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateModelVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateModelVersion(CreateModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateModelVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateModelVersionOperationRequest` | `src/AmazonFraudDetector/Requests/ModelVersionApi/CreateModelVersionOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorModelVersionApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorModelVersionApi.cs` |
| `CreateModelVersionError` | `src/AmazonFraudDetector/Errors/CreateModelVersionError.cs` |

### DeleteModelVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteModelVersion(DeleteModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteModelVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteModelVersionOperationRequest` | `src/AmazonFraudDetector/Requests/ModelVersionApi/DeleteModelVersionOperationRequest.cs` |
| `XAmzTargetDeleteModelVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteModelVersion.cs` |
| `DeleteModelVersionError` | `src/AmazonFraudDetector/Errors/DeleteModelVersionError.cs` |

### DescribeModelVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeModelVersions(DescribeModelVersionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeModelVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeModelVersionsOperationRequest` | `src/AmazonFraudDetector/Requests/ModelVersionApi/DescribeModelVersionsOperationRequest.cs` |
| `XAmzTargetDescribeModelVersions` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDescribeModelVersions.cs` |
| `DescribeModelVersionsError` | `src/AmazonFraudDetector/Errors/DescribeModelVersionsError.cs` |

### GetModelVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetModelVersion(GetModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetModelVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelVersionOperationRequest` | `src/AmazonFraudDetector/Requests/ModelVersionApi/GetModelVersionOperationRequest.cs` |
| `XAmzTargetGetModelVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetModelVersion.cs` |
| `GetModelVersionError` | `src/AmazonFraudDetector/Errors/GetModelVersionError.cs` |

### UpdateModelVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateModelVersion(UpdateModelVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateModelVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateModelVersionOperationRequest` | `src/AmazonFraudDetector/Requests/ModelVersionApi/UpdateModelVersionOperationRequest.cs` |
| `XAmzTargetUpdateModelVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateModelVersion.cs` |
| `UpdateModelVersionError` | `src/AmazonFraudDetector/Errors/UpdateModelVersionError.cs` |

