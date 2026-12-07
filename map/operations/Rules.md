<!-- Generated file — do not edit; regenerated with the SDK. -->

# Rules — operations

Accessor: `client.Rules` · Source: `src/AmazonFraudDetector/Api/Rules.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateRule

- **Auth**: `options.Sigv4`
- **Signature**: `CreateRule(CreateRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateRuleOperationRequest` | `src/AmazonFraudDetector/Requests/Rules/CreateRuleOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorRulesApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorRulesApi.cs` |
| `CreateRuleError` | `src/AmazonFraudDetector/Errors/CreateRuleError.cs` |

### DeleteRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRule(DeleteRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRuleOperationRequest` | `src/AmazonFraudDetector/Requests/Rules/DeleteRuleOperationRequest.cs` |
| `XAmzTargetDeleteRule` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetDeleteRule.cs` |
| `DeleteRuleError` | `src/AmazonFraudDetector/Errors/DeleteRuleError.cs` |

### GetRules

- **Auth**: `options.Sigv4`
- **Signature**: `GetRules(GetRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRulesOperationRequest` | `src/AmazonFraudDetector/Requests/Rules/GetRulesOperationRequest.cs` |
| `XAmzTargetGetRules` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetRules.cs` |
| `GetRulesError` | `src/AmazonFraudDetector/Errors/GetRulesError.cs` |

