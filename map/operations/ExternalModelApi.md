<!-- Generated file — do not edit; regenerated with the SDK. -->

# ExternalModelApi — operations

Accessor: `client.ExternalModelApi` · Source: `src/AmazonFraudDetector/Api/ExternalModelApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteExternalModel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteExternalModel(DeleteExternalModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteExternalModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteExternalModelOperationRequest` | `src/AmazonFraudDetector/Requests/ExternalModelApi/DeleteExternalModelOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorExternalModelApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorExternalModelApi.cs` |
| `DeleteExternalModelError` | `src/AmazonFraudDetector/Errors/DeleteExternalModelError.cs` |

### GetExternalModels

- **Auth**: `options.Sigv4`
- **Signature**: `GetExternalModels(GetExternalModelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetExternalModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetExternalModelsOperationRequest` | `src/AmazonFraudDetector/Requests/ExternalModelApi/GetExternalModelsOperationRequest.cs` |
| `XAmzTargetGetExternalModels` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetExternalModels.cs` |
| `GetExternalModelsError` | `src/AmazonFraudDetector/Errors/GetExternalModelsError.cs` |

### PutExternalModel

- **Auth**: `options.Sigv4`
- **Signature**: `PutExternalModel(PutExternalModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutExternalModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutExternalModelOperationRequest` | `src/AmazonFraudDetector/Requests/ExternalModelApi/PutExternalModelOperationRequest.cs` |
| `XAmzTargetPutExternalModel` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutExternalModel.cs` |
| `PutExternalModelError` | `src/AmazonFraudDetector/Errors/PutExternalModelError.cs` |

