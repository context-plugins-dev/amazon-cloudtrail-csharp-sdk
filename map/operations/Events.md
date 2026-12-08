<!-- Generated file — do not edit; regenerated with the SDK. -->

# Events — operations

Accessor: `client.Events` · Source: `src/AmazonCloudtrail/Api/Events.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### LookupEvents

- **Auth**: `options.Sigv4`
- **Signature**: `LookupEvents(LookupEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<LookupEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LookupEventsOperationRequest` | `src/AmazonCloudtrail/Requests/Events/LookupEventsOperationRequest.cs` |
| `XAmzTargetAwsCloudTrailEventsApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailEventsApi.cs` |
| `LookupEventsError` | `src/AmazonCloudtrail/Errors/LookupEventsError.cs` |

