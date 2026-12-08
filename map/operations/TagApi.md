<!-- Generated file — do not edit; regenerated with the SDK. -->

# TagApi — operations

Accessor: `client.TagApi` · Source: `src/AmazonCloudtrail/Api/TagApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTags

- **Auth**: `options.Sigv4`
- **Signature**: `AddTags(AddTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsOperationRequest` | `src/AmazonCloudtrail/Requests/TagApi/AddTagsOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailTagApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailTagApi.cs` |
| `AddTagsError` | `src/AmazonCloudtrail/Errors/AddTagsError.cs` |

### ListTags

- **Auth**: `options.Sigv4`
- **Signature**: `ListTags(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsOperationRequest` | `src/AmazonCloudtrail/Requests/TagApi/ListTagsOperationRequest.cs` |
| `XAmzTargetListTags` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListTags.cs` |
| `ListTagsError` | `src/AmazonCloudtrail/Errors/ListTagsError.cs` |

### RemoveTags

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTags(RemoveTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsOperationRequest` | `src/AmazonCloudtrail/Requests/TagApi/RemoveTagsOperationRequest.cs` |
| `XAmzTargetRemoveTags` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetRemoveTags.cs` |
| `RemoveTagsError` | `src/AmazonCloudtrail/Errors/RemoveTagsError.cs` |

