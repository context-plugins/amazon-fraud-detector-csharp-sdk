<!-- Generated file — do not edit; regenerated with the SDK. -->

# ListApi — operations

Accessor: `client.ListApi` · Source: `src/AmazonFraudDetector/Api/ListApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateList

- **Auth**: `options.Sigv4`
- **Signature**: `CreateList(CreateListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateListOperationRequest` | `src/AmazonFraudDetector/Requests/ListApi/CreateListOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorListApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorListApi.cs` |
| `CreateListError` | `src/AmazonFraudDetector/Errors/CreateListError.cs` |

### DeleteList

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteList(DeleteListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteListOperationRequest` | `src/AmazonFraudDetector/Requests/ListApi/DeleteListOperationRequest.cs` |
| `XAmzTargetDeleteList` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteList.cs` |
| `DeleteListError` | `src/AmazonFraudDetector/Errors/DeleteListError.cs` |

### UpdateList

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateList(UpdateListOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateListOperationRequest` | `src/AmazonFraudDetector/Requests/ListApi/UpdateListOperationRequest.cs` |
| `XAmzTargetUpdateList` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateList.cs` |
| `UpdateListError` | `src/AmazonFraudDetector/Errors/UpdateListError.cs` |

