<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonFraudDetector/Api/Operations.cs` · 15 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetDeleteEventsByEventTypeStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeleteEventsByEventTypeStatus(GetDeleteEventsByEventTypeStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDeleteEventsByEventTypeStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeleteEventsByEventTypeStatusOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/GetDeleteEventsByEventTypeStatusOperationRequest.cs` |
| `XAmzTargetAmazonFraudDetectorOperationsApi` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetAmazonFraudDetectorOperationsApi.cs` |
| `GetDeleteEventsByEventTypeStatusError` | `src/AmazonFraudDetector/Errors/GetDeleteEventsByEventTypeStatusError.cs` |

### GetEventPredictionMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventPredictionMetadata(GetEventPredictionMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventPredictionMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventPredictionMetadataOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/GetEventPredictionMetadataOperationRequest.cs` |
| `XAmzTargetGetEventPredictionMetadata` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetEventPredictionMetadata.cs` |
| `GetEventPredictionMetadataError` | `src/AmazonFraudDetector/Errors/GetEventPredictionMetadataError.cs` |

### GetKmsEncryptionKey

- **Auth**: `options.Sigv4`
- **Signature**: `GetKmsEncryptionKey(GetKmsEncryptionKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetKmsEncryptionKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetKmsEncryptionKeyRequest` | `src/AmazonFraudDetector/Requests/Operations/GetKmsEncryptionKeyRequest.cs` |
| `XAmzTargetGetKmsEncryptionKey` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetKmsEncryptionKey.cs` |
| `GetKmsEncryptionKeyError` | `src/AmazonFraudDetector/Errors/GetKmsEncryptionKeyError.cs` |

### GetListElements

- **Auth**: `options.Sigv4`
- **Signature**: `GetListElements(GetListElementsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetListElementsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListElementsOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/GetListElementsOperationRequest.cs` |
| `XAmzTargetGetListElements` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetListElements.cs` |
| `GetListElementsError` | `src/AmazonFraudDetector/Errors/GetListElementsError.cs` |

### GetListsMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `GetListsMetadata(GetListsMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetListsMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetListsMetadataOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/GetListsMetadataOperationRequest.cs` |
| `XAmzTargetGetListsMetadata` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetGetListsMetadata.cs` |
| `GetListsMetadataError` | `src/AmazonFraudDetector/Errors/GetListsMetadataError.cs` |

### ListEventPredictions

- **Auth**: `options.Sigv4`
- **Signature**: `ListEventPredictions(ListEventPredictionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEventPredictionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventPredictionsOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/ListEventPredictionsOperationRequest.cs` |
| `XAmzTargetListEventPredictions` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetListEventPredictions.cs` |
| `ListEventPredictionsError` | `src/AmazonFraudDetector/Errors/ListEventPredictionsError.cs` |

### PutKmsEncryptionKey

- **Auth**: `options.Sigv4`
- **Signature**: `PutKmsEncryptionKey(PutKmsEncryptionKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutKmsEncryptionKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutKmsEncryptionKeyOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/PutKmsEncryptionKeyOperationRequest.cs` |
| `XAmzTargetPutKmsEncryptionKey` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetPutKmsEncryptionKey.cs` |
| `PutKmsEncryptionKeyError` | `src/AmazonFraudDetector/Errors/PutKmsEncryptionKeyError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonFraudDetector/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonFraudDetector/Errors/UntagResourceError.cs` |

### UpdateDetectorVersionMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDetectorVersionMetadata(UpdateDetectorVersionMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDetectorVersionMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDetectorVersionMetadataOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UpdateDetectorVersionMetadataOperationRequest.cs` |
| `XAmzTargetUpdateDetectorVersionMetadata` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateDetectorVersionMetadata.cs` |
| `UpdateDetectorVersionMetadataError` | `src/AmazonFraudDetector/Errors/UpdateDetectorVersionMetadataError.cs` |

### UpdateDetectorVersionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDetectorVersionStatus(UpdateDetectorVersionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDetectorVersionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDetectorVersionStatusOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UpdateDetectorVersionStatusOperationRequest.cs` |
| `XAmzTargetUpdateDetectorVersionStatus` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateDetectorVersionStatus.cs` |
| `UpdateDetectorVersionStatusError` | `src/AmazonFraudDetector/Errors/UpdateDetectorVersionStatusError.cs` |

### UpdateEventLabel

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventLabel(UpdateEventLabelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEventLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventLabelOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UpdateEventLabelOperationRequest.cs` |
| `XAmzTargetUpdateEventLabel` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateEventLabel.cs` |
| `UpdateEventLabelError` | `src/AmazonFraudDetector/Errors/UpdateEventLabelError.cs` |

### UpdateModelVersionStatus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateModelVersionStatus(UpdateModelVersionStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateModelVersionStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateModelVersionStatusOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UpdateModelVersionStatusOperationRequest.cs` |
| `XAmzTargetUpdateModelVersionStatus` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateModelVersionStatus.cs` |
| `UpdateModelVersionStatusError` | `src/AmazonFraudDetector/Errors/UpdateModelVersionStatusError.cs` |

### UpdateRuleMetadata

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRuleMetadata(UpdateRuleMetadataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateRuleMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRuleMetadataOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UpdateRuleMetadataOperationRequest.cs` |
| `XAmzTargetUpdateRuleMetadata` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateRuleMetadata.cs` |
| `UpdateRuleMetadataError` | `src/AmazonFraudDetector/Errors/UpdateRuleMetadataError.cs` |

### UpdateRuleVersion

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRuleVersion(UpdateRuleVersionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateRuleVersionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRuleVersionOperationRequest` | `src/AmazonFraudDetector/Requests/Operations/UpdateRuleVersionOperationRequest.cs` |
| `XAmzTargetUpdateRuleVersion` | `src/AmazonFraudDetector/Models/Enums/XAmzTargetUpdateRuleVersion.cs` |
| `UpdateRuleVersionError` | `src/AmazonFraudDetector/Errors/UpdateRuleVersionError.cs` |

