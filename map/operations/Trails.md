<!-- Generated file — do not edit; regenerated with the SDK. -->

# Trails — operations

Accessor: `client.Trails` · Source: `src/AmazonCloudtrail/Api/Trails.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTrail

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTrail(CreateTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTrailOperationRequest` | `src/AmazonCloudtrail/Requests/Trails/CreateTrailOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailTrailsApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailTrailsApi.cs` |
| `CreateTrailError` | `src/AmazonCloudtrail/Errors/CreateTrailError.cs` |

### DeleteTrail

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTrail(DeleteTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrailOperationRequest` | `src/AmazonCloudtrail/Requests/Trails/DeleteTrailOperationRequest.cs` |
| `XAmzTargetDeleteTrail` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDeleteTrail.cs` |
| `DeleteTrailError` | `src/AmazonCloudtrail/Errors/DeleteTrailError.cs` |

### DescribeTrails

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTrails(DescribeTrailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTrailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTrailsOperationRequest` | `src/AmazonCloudtrail/Requests/Trails/DescribeTrailsOperationRequest.cs` |
| `XAmzTargetDescribeTrails` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDescribeTrails.cs` |
| `DescribeTrailsError` | `src/AmazonCloudtrail/Errors/DescribeTrailsError.cs` |

### GetTrail

- **Auth**: `options.Sigv4`
- **Signature**: `GetTrail(GetTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrailOperationRequest` | `src/AmazonCloudtrail/Requests/Trails/GetTrailOperationRequest.cs` |
| `XAmzTargetGetTrail` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetTrail.cs` |
| `GetTrailError` | `src/AmazonCloudtrail/Errors/GetTrailError.cs` |

### ListTrails

- **Auth**: `options.Sigv4`
- **Signature**: `ListTrails(ListTrailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTrailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTrailsOperationRequest` | `src/AmazonCloudtrail/Requests/Trails/ListTrailsOperationRequest.cs` |
| `XAmzTargetListTrails` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListTrails.cs` |
| `ListTrailsError` | `src/AmazonCloudtrail/Errors/ListTrailsError.cs` |

### UpdateTrail

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTrail(UpdateTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTrailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTrailOperationRequest` | `src/AmazonCloudtrail/Requests/Trails/UpdateTrailOperationRequest.cs` |
| `XAmzTargetUpdateTrail` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetUpdateTrail.cs` |
| `UpdateTrailError` | `src/AmazonCloudtrail/Errors/UpdateTrailError.cs` |

