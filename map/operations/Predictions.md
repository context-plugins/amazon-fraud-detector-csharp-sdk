<!-- Generated file — do not edit; regenerated with the SDK. -->

# Predictions — operations

Accessor: `client.Predictions` · Source: `src/AmazonFraudDetector/Api/Predictions.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetEventPrediction

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventPrediction(GetEventPredictionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventPredictionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventPredictionOperationRequest` | `src/AmazonFraudDetector/Requests/Predictions/GetEventPredictionOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorPredictionsApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorPredictionsApi.cs` |
| `GetEventPredictionError` | `src/AmazonFraudDetector/Errors/GetEventPredictionError.cs` |

