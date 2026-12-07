<!-- Generated file — do not edit; regenerated with the SDK. -->

# DetectorVersion — operations

Accessor: `client.DetectorVersion` · Source: `src/AmazonFraudDetector/Api/DetectorVersion.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDetectorVersion

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDetectorVersion(CreateDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateDetectorVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDetectorVersionOperationRequest` | `src/AmazonFraudDetector/Requests/DetectorVersion/CreateDetectorVersionOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorDetectorVersionApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorDetectorVersionApi.cs` |
| `CreateDetectorVersionError` | `src/AmazonFraudDetector/Errors/CreateDetectorVersionError.cs` |

### DeleteDetectorVersion

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDetectorVersion(DeleteDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDetectorVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDetectorVersionOperationRequest` | `src/AmazonFraudDetector/Requests/DetectorVersion/DeleteDetectorVersionOperationRequest.cs` |
| `XAmzTargetDeleteDetectorVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteDetectorVersion.cs` |
| `DeleteDetectorVersionError` | `src/AmazonFraudDetector/Errors/DeleteDetectorVersionError.cs` |

### GetDetectorVersion

- **Auth**: `options.Sigv4`
- **Signature**: `GetDetectorVersion(GetDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDetectorVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDetectorVersionOperationRequest` | `src/AmazonFraudDetector/Requests/DetectorVersion/GetDetectorVersionOperationRequest.cs` |
| `XAmzTargetGetDetectorVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetDetectorVersion.cs` |
| `GetDetectorVersionError` | `src/AmazonFraudDetector/Errors/GetDetectorVersionError.cs` |

### UpdateDetectorVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDetectorVersion(UpdateDetectorVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDetectorVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDetectorVersionOperationRequest` | `src/AmazonFraudDetector/Requests/DetectorVersion/UpdateDetectorVersionOperationRequest.cs` |
| `XAmzTargetUpdateDetectorVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateDetectorVersion.cs` |
| `UpdateDetectorVersionError` | `src/AmazonFraudDetector/Errors/UpdateDetectorVersionError.cs` |

