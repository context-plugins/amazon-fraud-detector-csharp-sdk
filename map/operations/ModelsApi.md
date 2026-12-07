<!-- Generated file — do not edit; regenerated with the SDK. -->

# ModelsApi — operations

Accessor: `client.ModelsApi` · Source: `src/AmazonFraudDetector/Api/ModelsApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateModel

- **Auth**: `options.Sigv4`
- **Signature**: `CreateModel(CreateModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateModelOperationRequest` | `src/AmazonFraudDetector/Requests/ModelsApi/CreateModelOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorModelsApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorModelsApi.cs` |
| `CreateModelError` | `src/AmazonFraudDetector/Errors/CreateModelError.cs` |

### DeleteModel

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteModel(DeleteModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteModelOperationRequest` | `src/AmazonFraudDetector/Requests/ModelsApi/DeleteModelOperationRequest.cs` |
| `XAmzTargetDeleteModel` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteModel.cs` |
| `DeleteModelError` | `src/AmazonFraudDetector/Errors/DeleteModelError.cs` |

### GetModels

- **Auth**: `options.Sigv4`
- **Signature**: `GetModels(GetModelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetModelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetModelsOperationRequest` | `src/AmazonFraudDetector/Requests/ModelsApi/GetModelsOperationRequest.cs` |
| `XAmzTargetGetModels` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetModels.cs` |
| `GetModelsError` | `src/AmazonFraudDetector/Errors/GetModelsError.cs` |

### UpdateModel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateModel(UpdateModelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateModelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateModelOperationRequest` | `src/AmazonFraudDetector/Requests/ModelsApi/UpdateModelOperationRequest.cs` |
| `XAmzTargetUpdateModel` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateModel.cs` |
| `UpdateModelError` | `src/AmazonFraudDetector/Errors/UpdateModelError.cs` |

