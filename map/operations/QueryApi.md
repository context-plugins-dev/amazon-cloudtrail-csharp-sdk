<!-- Generated file — do not edit; regenerated with the SDK. -->

# QueryApi — operations

Accessor: `client.QueryApi` · Source: `src/AmazonCloudtrail/Api/QueryApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelQuery

- **Auth**: `options.Sigv4`
- **Signature**: `CancelQuery(CancelQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelQueryOperationRequest` | `src/AmazonCloudtrail/Requests/QueryApi/CancelQueryOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailQueryApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailQueryApi.cs` |
| `CancelQueryError` | `src/AmazonCloudtrail/Errors/CancelQueryError.cs` |

### DescribeQuery

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQuery(DescribeQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQueryOperationRequest` | `src/AmazonCloudtrail/Requests/QueryApi/DescribeQueryOperationRequest.cs` |
| `XAmzTargetDescribeQuery` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDescribeQuery.cs` |
| `DescribeQueryError` | `src/AmazonCloudtrail/Errors/DescribeQueryError.cs` |

### GenerateQuery

- **Auth**: `options.Sigv4`
- **Signature**: `GenerateQuery(GenerateQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GenerateQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GenerateQueryOperationRequest` | `src/AmazonCloudtrail/Requests/QueryApi/GenerateQueryOperationRequest.cs` |
| `XAmzTargetGenerateQuery` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGenerateQuery.cs` |
| `GenerateQueryError` | `src/AmazonCloudtrail/Errors/GenerateQueryError.cs` |

### ListQueries

- **Auth**: `options.Sigv4`
- **Signature**: `ListQueries(ListQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListQueriesOperationRequest` | `src/AmazonCloudtrail/Requests/QueryApi/ListQueriesOperationRequest.cs` |
| `XAmzTargetListQueries` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListQueries.cs` |
| `ListQueriesError` | `src/AmazonCloudtrail/Errors/ListQueriesError.cs` |

### StartQuery

- **Auth**: `options.Sigv4`
- **Signature**: `StartQuery(StartQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryOperationRequest` | `src/AmazonCloudtrail/Requests/QueryApi/StartQueryOperationRequest.cs` |
| `XAmzTargetStartQuery` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStartQuery.cs` |
| `StartQueryError` | `src/AmazonCloudtrail/Errors/StartQueryError.cs` |

