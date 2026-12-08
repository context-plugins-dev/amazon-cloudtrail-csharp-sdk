<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventDataStores — operations

Accessor: `client.EventDataStores` · Source: `src/AmazonCloudtrail/Api/EventDataStores.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventDataStore

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventDataStore(CreateEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEventDataStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventDataStoreOperationRequest` | `src/AmazonCloudtrail/Requests/EventDataStores/CreateEventDataStoreOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailEventDataStoresApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailEventDataStoresApi.cs` |
| `CreateEventDataStoreError` | `src/AmazonCloudtrail/Errors/CreateEventDataStoreError.cs` |

### DeleteEventDataStore

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventDataStore(DeleteEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventDataStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventDataStoreOperationRequest` | `src/AmazonCloudtrail/Requests/EventDataStores/DeleteEventDataStoreOperationRequest.cs` |
| `XAmzTargetDeleteEventDataStore` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDeleteEventDataStore.cs` |
| `DeleteEventDataStoreError` | `src/AmazonCloudtrail/Errors/DeleteEventDataStoreError.cs` |

### GetEventDataStore

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventDataStore(GetEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventDataStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventDataStoreOperationRequest` | `src/AmazonCloudtrail/Requests/EventDataStores/GetEventDataStoreOperationRequest.cs` |
| `XAmzTargetGetEventDataStore` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetEventDataStore.cs` |
| `GetEventDataStoreError` | `src/AmazonCloudtrail/Errors/GetEventDataStoreError.cs` |

### ListEventDataStores

- **Auth**: `options.Sigv4`
- **Signature**: `ListEventDataStores(ListEventDataStoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEventDataStoresError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventDataStoresOperationRequest` | `src/AmazonCloudtrail/Requests/EventDataStores/ListEventDataStoresOperationRequest.cs` |
| `XAmzTargetListEventDataStores` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListEventDataStores.cs` |
| `ListEventDataStoresError` | `src/AmazonCloudtrail/Errors/ListEventDataStoresError.cs` |

### RestoreEventDataStore

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreEventDataStore(RestoreEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreEventDataStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreEventDataStoreOperationRequest` | `src/AmazonCloudtrail/Requests/EventDataStores/RestoreEventDataStoreOperationRequest.cs` |
| `XAmzTargetRestoreEventDataStore` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetRestoreEventDataStore.cs` |
| `RestoreEventDataStoreError` | `src/AmazonCloudtrail/Errors/RestoreEventDataStoreError.cs` |

### UpdateEventDataStore

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventDataStore(UpdateEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEventDataStoreError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventDataStoreOperationRequest` | `src/AmazonCloudtrail/Requests/EventDataStores/UpdateEventDataStoreOperationRequest.cs` |
| `XAmzTargetUpdateEventDataStore` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetUpdateEventDataStore.cs` |
| `UpdateEventDataStoreError` | `src/AmazonCloudtrail/Errors/UpdateEventDataStoreError.cs` |

