<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventTypes — operations

Accessor: `client.EventTypes` · Source: `src/AmazonFraudDetector/Api/EventTypes.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteEventType

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventType(DeleteEventTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventTypeOperationRequest` | `src/AmazonFraudDetector/Requests/EventTypes/DeleteEventTypeOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorEventTypesApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorEventTypesApi.cs` |
| `DeleteEventTypeError` | `src/AmazonFraudDetector/Errors/DeleteEventTypeError.cs` |

### GetEventTypes

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventTypes(GetEventTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventTypesOperationRequest` | `src/AmazonFraudDetector/Requests/EventTypes/GetEventTypesOperationRequest.cs` |
| `XAmzTargetGetEventTypes` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetEventTypes.cs` |
| `GetEventTypesError` | `src/AmazonFraudDetector/Errors/GetEventTypesError.cs` |

### PutEventType

- **Auth**: `options.Sigv4`
- **Signature**: `PutEventType(PutEventTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutEventTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEventTypeOperationRequest` | `src/AmazonFraudDetector/Requests/EventTypes/PutEventTypeOperationRequest.cs` |
| `XAmzTargetPutEventType` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutEventType.cs` |
| `PutEventTypeError` | `src/AmazonFraudDetector/Errors/PutEventTypeError.cs` |

