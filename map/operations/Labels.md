<!-- Generated file — do not edit; regenerated with the SDK. -->

# Labels — operations

Accessor: `client.Labels` · Source: `src/AmazonFraudDetector/Api/Labels.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteLabel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLabel(DeleteLabelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLabelOperationRequest` | `src/AmazonFraudDetector/Requests/Labels/DeleteLabelOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorLabelsApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorLabelsApi.cs` |
| `DeleteLabelError` | `src/AmazonFraudDetector/Errors/DeleteLabelError.cs` |

### GetLabels

- **Auth**: `options.Sigv4`
- **Signature**: `GetLabels(GetLabelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetLabelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLabelsOperationRequest` | `src/AmazonFraudDetector/Requests/Labels/GetLabelsOperationRequest.cs` |
| `XAmzTargetGetLabels` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetLabels.cs` |
| `GetLabelsError` | `src/AmazonFraudDetector/Errors/GetLabelsError.cs` |

### PutLabel

- **Auth**: `options.Sigv4`
- **Signature**: `PutLabel(PutLabelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLabelOperationRequest` | `src/AmazonFraudDetector/Requests/Labels/PutLabelOperationRequest.cs` |
| `XAmzTargetPutLabel` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutLabel.cs` |
| `PutLabelError` | `src/AmazonFraudDetector/Errors/PutLabelError.cs` |

