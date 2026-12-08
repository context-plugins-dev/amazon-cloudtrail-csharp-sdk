<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourcePolicy — operations

Accessor: `client.ResourcePolicy` · Source: `src/AmazonCloudtrail/Api/ResourcePolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyOperationRequest` | `src/AmazonCloudtrail/Requests/ResourcePolicy/DeleteResourcePolicyOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailResourcePolicyApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailResourcePolicyApi.cs` |
| `DeleteResourcePolicyError` | `src/AmazonCloudtrail/Errors/DeleteResourcePolicyError.cs` |

### GetResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy(GetResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicyOperationRequest` | `src/AmazonCloudtrail/Requests/ResourcePolicy/GetResourcePolicyOperationRequest.cs` |
| `XAmzTargetGetResourcePolicy` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetResourcePolicy.cs` |
| `GetResourcePolicyError` | `src/AmazonCloudtrail/Errors/GetResourcePolicyError.cs` |

### PutResourcePolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyOperationRequest` | `src/AmazonCloudtrail/Requests/ResourcePolicy/PutResourcePolicyOperationRequest.cs` |
| `XAmzTargetPutResourcePolicy` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetPutResourcePolicy.cs` |
| `PutResourcePolicyError` | `src/AmazonCloudtrail/Errors/PutResourcePolicyError.cs` |

