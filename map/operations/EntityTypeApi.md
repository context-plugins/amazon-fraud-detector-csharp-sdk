<!-- Generated file — do not edit; regenerated with the SDK. -->

# EntityTypeApi — operations

Accessor: `client.EntityTypeApi` · Source: `src/AmazonFraudDetector/Api/EntityTypeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteEntityType

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEntityType(DeleteEntityTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEntityTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEntityTypeOperationRequest` | `src/AmazonFraudDetector/Requests/EntityTypeApi/DeleteEntityTypeOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorEntityTypeApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorEntityTypeApi.cs` |
| `DeleteEntityTypeError` | `src/AmazonFraudDetector/Errors/DeleteEntityTypeError.cs` |

### GetEntityTypes

- **Auth**: `options.Sigv4`
- **Signature**: `GetEntityTypes(GetEntityTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEntityTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEntityTypesOperationRequest` | `src/AmazonFraudDetector/Requests/EntityTypeApi/GetEntityTypesOperationRequest.cs` |
| `XAmzTargetGetEntityTypes` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetEntityTypes.cs` |
| `GetEntityTypesError` | `src/AmazonFraudDetector/Errors/GetEntityTypesError.cs` |

### PutEntityType

- **Auth**: `options.Sigv4`
- **Signature**: `PutEntityType(PutEntityTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutEntityTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEntityTypeOperationRequest` | `src/AmazonFraudDetector/Requests/EntityTypeApi/PutEntityTypeOperationRequest.cs` |
| `XAmzTargetPutEntityType` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutEntityType.cs` |
| `PutEntityTypeError` | `src/AmazonFraudDetector/Errors/PutEntityTypeError.cs` |

