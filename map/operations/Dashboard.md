<!-- Generated file — do not edit; regenerated with the SDK. -->

# Dashboard — operations

Accessor: `client.Dashboard` · Source: `src/AmazonCloudtrail/Api/Dashboard.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDashboard(CreateDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDashboardOperationRequest` | `src/AmazonCloudtrail/Requests/Dashboard/CreateDashboardOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailDashboardApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailDashboardApi.cs` |
| `CreateDashboardError` | `src/AmazonCloudtrail/Errors/CreateDashboardError.cs` |

### DeleteDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDashboard(DeleteDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDashboardOperationRequest` | `src/AmazonCloudtrail/Requests/Dashboard/DeleteDashboardOperationRequest.cs` |
| `XAmzTargetDeleteDashboard` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDeleteDashboard.cs` |
| `DeleteDashboardError` | `src/AmazonCloudtrail/Errors/DeleteDashboardError.cs` |

### GetDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `GetDashboard(GetDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDashboardOperationRequest` | `src/AmazonCloudtrail/Requests/Dashboard/GetDashboardOperationRequest.cs` |
| `XAmzTargetGetDashboard` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetDashboard.cs` |
| `GetDashboardError` | `src/AmazonCloudtrail/Errors/GetDashboardError.cs` |

### ListDashboards

- **Auth**: `options.Sigv4`
- **Signature**: `ListDashboards(ListDashboardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDashboardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDashboardsOperationRequest` | `src/AmazonCloudtrail/Requests/Dashboard/ListDashboardsOperationRequest.cs` |
| `XAmzTargetListDashboards` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListDashboards.cs` |
| `ListDashboardsError` | `src/AmazonCloudtrail/Errors/ListDashboardsError.cs` |

### UpdateDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDashboard(UpdateDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDashboardOperationRequest` | `src/AmazonCloudtrail/Requests/Dashboard/UpdateDashboardOperationRequest.cs` |
| `XAmzTargetUpdateDashboard` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetUpdateDashboard.cs` |
| `UpdateDashboardError` | `src/AmazonCloudtrail/Errors/UpdateDashboardError.cs` |

