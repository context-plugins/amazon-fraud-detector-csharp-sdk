<!-- Generated file — do not edit; regenerated with the SDK. -->

# VariableApi — operations

Accessor: `client.VariableApi` · Source: `src/AmazonFraudDetector/Api/VariableApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchCreateVariable

- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateVariable(BatchCreateVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchCreateVariableApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateVariableOperationRequest` | `src/AmazonFraudDetector/Requests/VariableApi/BatchCreateVariableOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorVariableApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorVariableApi.cs` |
| `BatchCreateVariableApiError` | `src/AmazonFraudDetector/Errors/BatchCreateVariableApiError.cs` |

### BatchGetVariable

- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetVariable(BatchGetVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BatchGetVariableApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetVariableOperationRequest` | `src/AmazonFraudDetector/Requests/VariableApi/BatchGetVariableOperationRequest.cs` |
| `XAmzTargetBatchGetVariable` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetBatchGetVariable.cs` |
| `BatchGetVariableApiError` | `src/AmazonFraudDetector/Errors/BatchGetVariableApiError.cs` |

### CreateVariable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateVariable(CreateVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateVariableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVariableOperationRequest` | `src/AmazonFraudDetector/Requests/VariableApi/CreateVariableOperationRequest.cs` |
| `XAmzTargetCreateVariable` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetCreateVariable.cs` |
| `CreateVariableError` | `src/AmazonFraudDetector/Errors/CreateVariableError.cs` |

### DeleteVariable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVariable(DeleteVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteVariableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVariableOperationRequest` | `src/AmazonFraudDetector/Requests/VariableApi/DeleteVariableOperationRequest.cs` |
| `XAmzTargetDeleteVariable` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteVariable.cs` |
| `DeleteVariableError` | `src/AmazonFraudDetector/Errors/DeleteVariableError.cs` |

### GetVariables

- **Auth**: `options.Sigv4`
- **Signature**: `GetVariables(GetVariablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetVariablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetVariablesOperationRequest` | `src/AmazonFraudDetector/Requests/VariableApi/GetVariablesOperationRequest.cs` |
| `XAmzTargetGetVariables` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetVariables.cs` |
| `GetVariablesError` | `src/AmazonFraudDetector/Errors/GetVariablesError.cs` |

### UpdateVariable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVariable(UpdateVariableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateVariableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVariableOperationRequest` | `src/AmazonFraudDetector/Requests/VariableApi/UpdateVariableOperationRequest.cs` |
| `XAmzTargetUpdateVariable` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateVariable.cs` |
| `UpdateVariableError` | `src/AmazonFraudDetector/Errors/UpdateVariableError.cs` |

