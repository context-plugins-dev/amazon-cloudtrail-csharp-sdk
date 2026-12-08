<!-- Generated file — do not edit; regenerated with the SDK. -->

# Import — operations

Accessor: `client.Import` · Source: `src/AmazonCloudtrail/Api/Import.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetImport

- **Auth**: `options.Sigv4`
- **Signature**: `GetImport(GetImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetImportOperationRequest` | `src/AmazonCloudtrail/Requests/Import/GetImportOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailImportApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailImportApi.cs` |
| `GetImportError` | `src/AmazonCloudtrail/Errors/GetImportError.cs` |

### ListImports

- **Auth**: `options.Sigv4`
- **Signature**: `ListImports(ListImportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListImportsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImportsOperationRequest` | `src/AmazonCloudtrail/Requests/Import/ListImportsOperationRequest.cs` |
| `XAmzTargetListImports` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListImports.cs` |
| `ListImportsError` | `src/AmazonCloudtrail/Errors/ListImportsError.cs` |

### StartImport

- **Auth**: `options.Sigv4`
- **Signature**: `StartImport(StartImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartImportOperationRequest` | `src/AmazonCloudtrail/Requests/Import/StartImportOperationRequest.cs` |
| `XAmzTargetStartImport` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStartImport.cs` |
| `StartImportError` | `src/AmazonCloudtrail/Errors/StartImportError.cs` |

### StopImport

- **Auth**: `options.Sigv4`
- **Signature**: `StopImport(StopImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopImportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopImportOperationRequest` | `src/AmazonCloudtrail/Requests/Import/StopImportOperationRequest.cs` |
| `XAmzTargetStopImport` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStopImport.cs` |
| `StopImportError` | `src/AmazonCloudtrail/Errors/StopImportError.cs` |

