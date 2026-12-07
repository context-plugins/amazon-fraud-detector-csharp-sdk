<!-- Generated file — do not edit; regenerated with the SDK. -->

# Detectors — operations

Accessor: `client.Detectors` · Source: `src/AmazonFraudDetector/Api/Detectors.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDetector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDetector(DeleteDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDetectorOperationRequest` | `src/AmazonFraudDetector/Requests/Detectors/DeleteDetectorOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorDetectorsApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorDetectorsApi.cs` |
| `DeleteDetectorError` | `src/AmazonFraudDetector/Errors/DeleteDetectorError.cs` |

### DescribeDetector

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDetector(DescribeDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDetectorOperationRequest` | `src/AmazonFraudDetector/Requests/Detectors/DescribeDetectorOperationRequest.cs` |
| `XAmzTargetDescribeDetector` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDescribeDetector.cs` |
| `DescribeDetectorError` | `src/AmazonFraudDetector/Errors/DescribeDetectorError.cs` |

### GetDetectors

- **Auth**: `options.Sigv4`
- **Signature**: `GetDetectors(GetDetectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDetectorsOperationRequest` | `src/AmazonFraudDetector/Requests/Detectors/GetDetectorsOperationRequest.cs` |
| `XAmzTargetGetDetectors` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetDetectors.cs` |
| `GetDetectorsError` | `src/AmazonFraudDetector/Errors/GetDetectorsError.cs` |

### PutDetector

- **Auth**: `options.Sigv4`
- **Signature**: `PutDetector(PutDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDetectorOperationRequest` | `src/AmazonFraudDetector/Requests/Detectors/PutDetectorOperationRequest.cs` |
| `XAmzTargetPutDetector` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutDetector.cs` |
| `PutDetectorError` | `src/AmazonFraudDetector/Errors/PutDetectorError.cs` |

