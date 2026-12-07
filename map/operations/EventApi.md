<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventApi — operations

Accessor: `client.EventApi` · Source: `src/AmazonFraudDetector/Api/EventApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteEvent

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEvent(DeleteEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventOperationRequest` | `src/AmazonFraudDetector/Requests/EventApi/DeleteEventOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorEventApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorEventApi.cs` |
| `DeleteEventError` | `src/AmazonFraudDetector/Errors/DeleteEventError.cs` |

### DeleteEventsByEventType

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventsByEventType(DeleteEventsByEventTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventsByEventTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventsByEventTypeOperationRequest` | `src/AmazonFraudDetector/Requests/EventApi/DeleteEventsByEventTypeOperationRequest.cs` |
| `XAmzTargetDeleteEventsByEventType` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteEventsByEventType.cs` |
| `DeleteEventsByEventTypeError` | `src/AmazonFraudDetector/Errors/DeleteEventsByEventTypeError.cs` |

### GetEvent

- **Auth**: `options.Sigv4`
- **Signature**: `GetEvent(GetEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventOperationRequest` | `src/AmazonFraudDetector/Requests/EventApi/GetEventOperationRequest.cs` |
| `XAmzTargetGetEvent` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetEvent.cs` |
| `GetEventError` | `src/AmazonFraudDetector/Errors/GetEventError.cs` |

### SendEvent

- **Auth**: `options.Sigv4`
- **Signature**: `SendEvent(SendEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SendEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SendEventOperationRequest` | `src/AmazonFraudDetector/Requests/EventApi/SendEventOperationRequest.cs` |
| `XAmzTargetSendEvent` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetSendEvent.cs` |
| `SendEventError` | `src/AmazonFraudDetector/Errors/SendEventError.cs` |

