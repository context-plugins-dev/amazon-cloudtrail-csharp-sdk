<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudtrail/Api/Operations.cs` · 24 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeregisterOrganizationDelegatedAdmin

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterOrganizationDelegatedAdmin(DeregisterOrganizationDelegatedAdminOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeregisterOrganizationDelegatedAdminError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterOrganizationDelegatedAdminOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/DeregisterOrganizationDelegatedAdminOperationRequest.cs` |
| `XAmzTargetDeregisterOrganizationDelegatedAdmin` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDeregisterOrganizationDelegatedAdmin.cs` |
| `DeregisterOrganizationDelegatedAdminError` | `src/AmazonCloudtrail/Errors/DeregisterOrganizationDelegatedAdminError.cs` |

### DisableFederation

- **Auth**: `options.Sigv4`
- **Signature**: `DisableFederation(DisableFederationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableFederationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableFederationOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/DisableFederationOperationRequest.cs` |
| `XAmzTargetDisableFederation` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetDisableFederation.cs` |
| `DisableFederationError` | `src/AmazonCloudtrail/Errors/DisableFederationError.cs` |

### EnableFederation

- **Auth**: `options.Sigv4`
- **Signature**: `EnableFederation(EnableFederationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableFederationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableFederationOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/EnableFederationOperationRequest.cs` |
| `XAmzTargetEnableFederation` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetEnableFederation.cs` |
| `EnableFederationError` | `src/AmazonCloudtrail/Errors/EnableFederationError.cs` |

### GetEventConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventConfiguration(GetEventConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventConfigurationOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/GetEventConfigurationOperationRequest.cs` |
| `XAmzTargetGetEventConfiguration` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetEventConfiguration.cs` |
| `GetEventConfigurationError` | `src/AmazonCloudtrail/Errors/GetEventConfigurationError.cs` |

### GetEventSelectors

- **Auth**: `options.Sigv4`
- **Signature**: `GetEventSelectors(GetEventSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetEventSelectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetEventSelectorsOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/GetEventSelectorsOperationRequest.cs` |
| `XAmzTargetGetEventSelectors` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetEventSelectors.cs` |
| `GetEventSelectorsError` | `src/AmazonCloudtrail/Errors/GetEventSelectorsError.cs` |

### GetInsightSelectors

- **Auth**: `options.Sigv4`
- **Signature**: `GetInsightSelectors(GetInsightSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetInsightSelectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInsightSelectorsOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/GetInsightSelectorsOperationRequest.cs` |
| `XAmzTargetGetInsightSelectors` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetInsightSelectors.cs` |
| `GetInsightSelectorsError` | `src/AmazonCloudtrail/Errors/GetInsightSelectorsError.cs` |

### GetQueryResults

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryResults(GetQueryResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetQueryResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryResultsOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/GetQueryResultsOperationRequest.cs` |
| `XAmzTargetGetQueryResults` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetQueryResults.cs` |
| `GetQueryResultsError` | `src/AmazonCloudtrail/Errors/GetQueryResultsError.cs` |

### GetTrailStatus

- **Auth**: `options.Sigv4`
- **Signature**: `GetTrailStatus(GetTrailStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTrailStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrailStatusOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/GetTrailStatusOperationRequest.cs` |
| `XAmzTargetGetTrailStatus` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetGetTrailStatus.cs` |
| `GetTrailStatusError` | `src/AmazonCloudtrail/Errors/GetTrailStatusError.cs` |

### ListImportFailures

- **Auth**: `options.Sigv4`
- **Signature**: `ListImportFailures(ListImportFailuresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListImportFailuresError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListImportFailuresOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/ListImportFailuresOperationRequest.cs` |
| `XAmzTargetListImportFailures` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListImportFailures.cs` |
| `ListImportFailuresError` | `src/AmazonCloudtrail/Errors/ListImportFailuresError.cs` |

### ListInsightsData

- **Auth**: `options.Sigv4`
- **Signature**: `ListInsightsData(ListInsightsDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListInsightsDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInsightsDataOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/ListInsightsDataOperationRequest.cs` |
| `XAmzTargetListInsightsData` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListInsightsData.cs` |
| `ListInsightsDataError` | `src/AmazonCloudtrail/Errors/ListInsightsDataError.cs` |

### ListInsightsMetricData

- **Auth**: `options.Sigv4`
- **Signature**: `ListInsightsMetricData(ListInsightsMetricDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListInsightsMetricDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInsightsMetricDataOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/ListInsightsMetricDataOperationRequest.cs` |
| `XAmzTargetListInsightsMetricData` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListInsightsMetricData.cs` |
| `ListInsightsMetricDataError` | `src/AmazonCloudtrail/Errors/ListInsightsMetricDataError.cs` |

### ListPublicKeys

- **Auth**: `options.Sigv4`
- **Signature**: `ListPublicKeys(ListPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPublicKeysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPublicKeysOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/ListPublicKeysOperationRequest.cs` |
| `XAmzTargetListPublicKeys` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetListPublicKeys.cs` |
| `ListPublicKeysError` | `src/AmazonCloudtrail/Errors/ListPublicKeysError.cs` |

### LookupEvents2

- **Auth**: `options.Sigv4`
- **Signature**: `LookupEvents2(LookupEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<LookupEvents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LookupEvents2Request` | `src/AmazonCloudtrail/Requests/Operations/LookupEvents2Request.cs` |
| `XAmzTargetAwsCloudTrailEventsApi` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetAwsCloudTrailEventsApi.cs` |
| `LookupEvents2Error` | `src/AmazonCloudtrail/Errors/LookupEvents2Error.cs` |

### PutAuditEvents

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAuditEvents(PutAuditEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ChannelArn`
- **Query params (wire ← C#)**: `channelArn` ← `ChannelArn`, `externalId` ← `ExternalId`
- **Returns**: `PutAuditEventsResponse`
- **Error**: `ApiException<PutAuditEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetChannelInsufficientPermission([NotNullWhen(true)] out ChannelInsufficientPermission? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAuditEventsOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/PutAuditEventsOperationRequest.cs` |
| `PutAuditEventsRequest` | `src/AmazonCloudtrail/Models/PutAuditEventsRequest.cs` |
| `PutAuditEventsResponse` | `src/AmazonCloudtrail/Models/PutAuditEventsResponse.cs` |
| `PutAuditEventsError` | `src/AmazonCloudtrail/Errors/PutAuditEventsError.cs` |
| `ChannelInsufficientPermission` | `src/AmazonCloudtrail/Models/ChannelInsufficientPermission.cs` |

### PutEventConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutEventConfiguration(PutEventConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutEventConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEventConfigurationOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/PutEventConfigurationOperationRequest.cs` |
| `XAmzTargetPutEventConfiguration` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetPutEventConfiguration.cs` |
| `PutEventConfigurationError` | `src/AmazonCloudtrail/Errors/PutEventConfigurationError.cs` |

### PutEventSelectors

- **Auth**: `options.Sigv4`
- **Signature**: `PutEventSelectors(PutEventSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutEventSelectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEventSelectorsOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/PutEventSelectorsOperationRequest.cs` |
| `XAmzTargetPutEventSelectors` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetPutEventSelectors.cs` |
| `PutEventSelectorsError` | `src/AmazonCloudtrail/Errors/PutEventSelectorsError.cs` |

### PutInsightSelectors

- **Auth**: `options.Sigv4`
- **Signature**: `PutInsightSelectors(PutInsightSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutInsightSelectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutInsightSelectorsOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/PutInsightSelectorsOperationRequest.cs` |
| `XAmzTargetPutInsightSelectors` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetPutInsightSelectors.cs` |
| `PutInsightSelectorsError` | `src/AmazonCloudtrail/Errors/PutInsightSelectorsError.cs` |

### RegisterOrganizationDelegatedAdmin

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterOrganizationDelegatedAdmin(RegisterOrganizationDelegatedAdminOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RegisterOrganizationDelegatedAdminError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterOrganizationDelegatedAdminOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/RegisterOrganizationDelegatedAdminOperationRequest.cs` |
| `XAmzTargetRegisterOrganizationDelegatedAdmin` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetRegisterOrganizationDelegatedAdmin.cs` |
| `RegisterOrganizationDelegatedAdminError` | `src/AmazonCloudtrail/Errors/RegisterOrganizationDelegatedAdminError.cs` |

### SearchSampleQueries

- **Auth**: `options.Sigv4`
- **Signature**: `SearchSampleQueries(SearchSampleQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SearchSampleQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchSampleQueriesOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/SearchSampleQueriesOperationRequest.cs` |
| `XAmzTargetSearchSampleQueries` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetSearchSampleQueries.cs` |
| `SearchSampleQueriesError` | `src/AmazonCloudtrail/Errors/SearchSampleQueriesError.cs` |

### StartDashboardRefresh

- **Auth**: `options.Sigv4`
- **Signature**: `StartDashboardRefresh(StartDashboardRefreshOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartDashboardRefreshError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDashboardRefreshOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/StartDashboardRefreshOperationRequest.cs` |
| `XAmzTargetStartDashboardRefresh` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStartDashboardRefresh.cs` |
| `StartDashboardRefreshError` | `src/AmazonCloudtrail/Errors/StartDashboardRefreshError.cs` |

### StartEventDataStoreIngestion

- **Auth**: `options.Sigv4`
- **Signature**: `StartEventDataStoreIngestion(StartEventDataStoreIngestionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartEventDataStoreIngestionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartEventDataStoreIngestionOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/StartEventDataStoreIngestionOperationRequest.cs` |
| `XAmzTargetStartEventDataStoreIngestion` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStartEventDataStoreIngestion.cs` |
| `StartEventDataStoreIngestionError` | `src/AmazonCloudtrail/Errors/StartEventDataStoreIngestionError.cs` |

### StartLogging

- **Auth**: `options.Sigv4`
- **Signature**: `StartLogging(StartLoggingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartLoggingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartLoggingOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/StartLoggingOperationRequest.cs` |
| `XAmzTargetStartLogging` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStartLogging.cs` |
| `StartLoggingError` | `src/AmazonCloudtrail/Errors/StartLoggingError.cs` |

### StopEventDataStoreIngestion

- **Auth**: `options.Sigv4`
- **Signature**: `StopEventDataStoreIngestion(StopEventDataStoreIngestionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopEventDataStoreIngestionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopEventDataStoreIngestionOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/StopEventDataStoreIngestionOperationRequest.cs` |
| `XAmzTargetStopEventDataStoreIngestion` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStopEventDataStoreIngestion.cs` |
| `StopEventDataStoreIngestionError` | `src/AmazonCloudtrail/Errors/StopEventDataStoreIngestionError.cs` |

### StopLogging

- **Auth**: `options.Sigv4`
- **Signature**: `StopLogging(StopLoggingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopLoggingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopLoggingOperationRequest` | `src/AmazonCloudtrail/Requests/Operations/StopLoggingOperationRequest.cs` |
| `XAmzTargetStopLogging` | `src/AmazonCloudtrail/Models/Enums/XAmzTargetStopLogging.cs` |
| `StopLoggingError` | `src/AmazonCloudtrail/Errors/StopLoggingError.cs` |

