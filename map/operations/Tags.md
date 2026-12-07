<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonFraudDetector/Api/Tags.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonFraudDetector/Requests/Tags/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorTagsApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorTagsApi.cs` |
| `ListTagsForResourceError` | `src/AmazonFraudDetector/Errors/ListTagsForResourceError.cs` |

### TagResource2

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource2Request` | `src/AmazonFraudDetector/Requests/Tags/TagResource2Request.cs` |
| `XAmzTargetTagResource` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResource2Error` | `src/AmazonFraudDetector/Errors/TagResource2Error.cs` |

