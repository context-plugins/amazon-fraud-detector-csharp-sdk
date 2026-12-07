<!-- Generated file — do not edit; regenerated with the SDK. -->

# OutcomeApi — operations

Accessor: `client.OutcomeApi` · Source: `src/AmazonFraudDetector/Api/OutcomeApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteOutcome

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteOutcome(DeleteOutcomeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteOutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteOutcomeOperationRequest` | `src/AmazonFraudDetector/Requests/OutcomeApi/DeleteOutcomeOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorOutcomeApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorOutcomeApi.cs` |
| `DeleteOutcomeError` | `src/AmazonFraudDetector/Errors/DeleteOutcomeError.cs` |

### GetOutcomes

- **Auth**: `options.Sigv4`
- **Signature**: `GetOutcomes(GetOutcomesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetOutcomesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOutcomesOperationRequest` | `src/AmazonFraudDetector/Requests/OutcomeApi/GetOutcomesOperationRequest.cs` |
| `XAmzTargetGetOutcomes` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetOutcomes.cs` |
| `GetOutcomesError` | `src/AmazonFraudDetector/Errors/GetOutcomesError.cs` |

### PutOutcome

- **Auth**: `options.Sigv4`
- **Signature**: `PutOutcome(PutOutcomeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutOutcomeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutOutcomeOperationRequest` | `src/AmazonFraudDetector/Requests/OutcomeApi/PutOutcomeOperationRequest.cs` |
| `XAmzTargetPutOutcome` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutOutcome.cs` |
| `PutOutcomeError` | `src/AmazonFraudDetector/Errors/PutOutcomeError.cs` |

