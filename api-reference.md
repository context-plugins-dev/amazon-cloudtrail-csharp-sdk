# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudtrailClient](src/AmazonCloudtrail/AmazonCloudtrailClient.cs)

## ChannelApi

> Source: [ChannelApi](src/AmazonCloudtrail/Api/ChannelApi.cs)

<details>
<summary><code>Task CreateChannel(CreateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Creates a channel for CloudTrail to ingest events from a partner or external source. After you create a channel, a CloudTrail Lake event data store can log events from the partner or source that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChannelApi.CreateChannel(new CreateChannelOperationRequest
    {
        XAmzTarget = XAmzTarget.CloudTrail20131101CreateChannel,
    });
}
catch (ApiException<CreateChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateChannelOperationRequest](src/AmazonCloudtrail/Requests/ChannelApi/CreateChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[CreateChannelError](src/AmazonCloudtrail/Errors/CreateChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteChannel(DeleteChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Deletes a channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChannelApi.DeleteChannel(new DeleteChannelOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteChannel.CloudTrail20131101DeleteChannel,
    });
}
catch (ApiException<DeleteChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteChannelOperationRequest](src/AmazonCloudtrail/Requests/ChannelApi/DeleteChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DeleteChannelError](src/AmazonCloudtrail/Errors/DeleteChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetChannel(GetChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns information about a specific channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChannelApi.GetChannel(new GetChannelOperationRequest
    {
        XAmzTarget = XAmzTargetGetChannel.CloudTrail20131101GetChannel,
    });
}
catch (ApiException<GetChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetChannelOperationRequest](src/AmazonCloudtrail/Requests/ChannelApi/GetChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetChannelError](src/AmazonCloudtrail/Errors/GetChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListChannels(ListChannelsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Lists the channels in the current account, and their source names.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChannelApi.ListChannels(new ListChannelsOperationRequest
    {
        XAmzTarget = XAmzTargetListChannels.CloudTrail20131101ListChannels,
    });
}
catch (ApiException<ListChannelsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListChannelsOperationRequest](src/AmazonCloudtrail/Requests/ChannelApi/ListChannelsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListChannelsError](src/AmazonCloudtrail/Errors/ListChannelsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateChannel(UpdateChannelOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Updates a channel specified by a required channel ARN or UUID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ChannelApi.UpdateChannel(new UpdateChannelOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateChannel.CloudTrail20131101UpdateChannel,
    });
}
catch (ApiException<UpdateChannelError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateChannelOperationRequest](src/AmazonCloudtrail/Requests/ChannelApi/UpdateChannelOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[UpdateChannelError](src/AmazonCloudtrail/Errors/UpdateChannelError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Dashboard

> Source: [Dashboard](src/AmazonCloudtrail/Api/Dashboard.cs)

<details>
<summary><code>Task CreateDashboard(CreateDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Creates a custom dashboard or the Highlights dashboard. Custom dashboards - Custom dashboards allow you to query events in any event data store type. You can add up to 10 widgets to a custom dashboard. You can manually refresh a custom dashboard, or you can set a refresh schedule. Highlights dashboard - You can create the Highlights dashboard to see a summary of key user activities and API usage across all your event data stores. CloudTrail Lake manages the Highlights dashboard and refreshes the dashboard every 6 hours. To create the Highlights dashboard, you must set and enable a refresh schedule. CloudTrail runs queries to populate the dashboard's widgets during a manual or scheduled refresh. CloudTrail must be granted permissions to run the StartQuery operation on your behalf. To provide permissions, run the PutResourcePolicy operation to attach a resource-based policy to each event data store. For more inform

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboard.CreateDashboard(new CreateDashboardOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailDashboardApi.CloudTrail20131101CreateDashboard,
    });
}
catch (ApiException<CreateDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDashboardOperationRequest](src/AmazonCloudtrail/Requests/Dashboard/CreateDashboardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[CreateDashboardError](src/AmazonCloudtrail/Errors/CreateDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDashboard(DeleteDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Deletes the specified dashboard. You cannot delete a dashboard that has termination protection enabled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboard.DeleteDashboard(new DeleteDashboardOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteDashboard.CloudTrail20131101DeleteDashboard,
    });
}
catch (ApiException<DeleteDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDashboardOperationRequest](src/AmazonCloudtrail/Requests/Dashboard/DeleteDashboardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DeleteDashboardError](src/AmazonCloudtrail/Errors/DeleteDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDashboard(GetDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns the specified dashboard.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboard.GetDashboard(new GetDashboardOperationRequest
    {
        XAmzTarget = XAmzTargetGetDashboard.CloudTrail20131101GetDashboard,
    });
}
catch (ApiException<GetDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDashboardOperationRequest](src/AmazonCloudtrail/Requests/Dashboard/GetDashboardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetDashboardError](src/AmazonCloudtrail/Errors/GetDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDashboards(ListDashboardsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns information about all dashboards in the account, in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboard.ListDashboards(new ListDashboardsOperationRequest
    {
        XAmzTarget = XAmzTargetListDashboards.CloudTrail20131101ListDashboards,
    });
}
catch (ApiException<ListDashboardsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDashboardsOperationRequest](src/AmazonCloudtrail/Requests/Dashboard/ListDashboardsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListDashboardsError](src/AmazonCloudtrail/Errors/ListDashboardsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDashboard(UpdateDashboardOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Updates the specified dashboard. To set a refresh schedule, CloudTrail must be granted permissions to run the StartDashboardRefresh operation to refresh the dashboard on your behalf. To provide permissions, run the PutResourcePolicy operation to attach a resource-based policy to the dashboard. For more information, see Resource-based policy example for a dashboard in the CloudTrail User Guide. CloudTrail runs queries to populate the dashboard's widgets during a manual or scheduled refresh. CloudTrail must be granted permissions to run the StartQuery operation on your behalf. To provide permissions, run the PutResourcePolicy operation to attach a resource-based policy to each event data store. For more information, see Example: Allow CloudTrail to run queries to populate a dashboard in the CloudTrail User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Dashboard.UpdateDashboard(new UpdateDashboardOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDashboard.CloudTrail20131101UpdateDashboard,
    });
}
catch (ApiException<UpdateDashboardError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDashboardOperationRequest](src/AmazonCloudtrail/Requests/Dashboard/UpdateDashboardOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[UpdateDashboardError](src/AmazonCloudtrail/Errors/UpdateDashboardError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventDataStores

> Source: [EventDataStores](src/AmazonCloudtrail/Api/EventDataStores.cs)

<details>
<summary><code>Task CreateEventDataStore(CreateEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Creates a new event data store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventDataStores.CreateEventDataStore(new CreateEventDataStoreOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailEventDataStoresApi.CloudTrail20131101CreateEventDataStore,
    });
}
catch (ApiException<CreateEventDataStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventDataStoreOperationRequest](src/AmazonCloudtrail/Requests/EventDataStores/CreateEventDataStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[CreateEventDataStoreError](src/AmazonCloudtrail/Errors/CreateEventDataStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventDataStore(DeleteEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Disables the event data store specified by EventDataStore, which accepts an event data store ARN. After you run DeleteEventDataStore, the event data store enters a PENDING_DELETION state, and is automatically deleted after a wait period of seven days. TerminationProtectionEnabled must be set to False on the event data store and the FederationStatus must be DISABLED. You cannot delete an event data store if TerminationProtectionEnabled is True or the FederationStatus is ENABLED. After you run DeleteEventDataStore on an event data store, you cannot run ListQueries, DescribeQuery, or GetQueryResults on queries that are using an event data store in a PENDING_DELETION state. An event data store in the PENDING_DELETION state does not incur costs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventDataStores.DeleteEventDataStore(new DeleteEventDataStoreOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteEventDataStore.CloudTrail20131101DeleteEventDataStore,
    });
}
catch (ApiException<DeleteEventDataStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventDataStoreOperationRequest](src/AmazonCloudtrail/Requests/EventDataStores/DeleteEventDataStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DeleteEventDataStoreError](src/AmazonCloudtrail/Errors/DeleteEventDataStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEventDataStore(GetEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns information about an event data store specified as either an ARN or the ID portion of the ARN.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventDataStores.GetEventDataStore(new GetEventDataStoreOperationRequest
    {
        XAmzTarget = XAmzTargetGetEventDataStore.CloudTrail20131101GetEventDataStore,
    });
}
catch (ApiException<GetEventDataStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventDataStoreOperationRequest](src/AmazonCloudtrail/Requests/EventDataStores/GetEventDataStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetEventDataStoreError](src/AmazonCloudtrail/Errors/GetEventDataStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEventDataStores(ListEventDataStoresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns information about all event data stores in the account, in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventDataStores.ListEventDataStores(new ListEventDataStoresOperationRequest
    {
        XAmzTarget = XAmzTargetListEventDataStores.CloudTrail20131101ListEventDataStores,
    });
}
catch (ApiException<ListEventDataStoresError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventDataStoresOperationRequest](src/AmazonCloudtrail/Requests/EventDataStores/ListEventDataStoresOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListEventDataStoresError](src/AmazonCloudtrail/Errors/ListEventDataStoresError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreEventDataStore(RestoreEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Restores a deleted event data store specified by EventDataStore, which accepts an event data store ARN. You can only restore a deleted event data store within the seven-day wait period after deletion. Restoring an event data store can take several minutes, depending on the size of the event data store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventDataStores.RestoreEventDataStore(new RestoreEventDataStoreOperationRequest
    {
        XAmzTarget = XAmzTargetRestoreEventDataStore.CloudTrail20131101RestoreEventDataStore,
    });
}
catch (ApiException<RestoreEventDataStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreEventDataStoreOperationRequest](src/AmazonCloudtrail/Requests/EventDataStores/RestoreEventDataStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[RestoreEventDataStoreError](src/AmazonCloudtrail/Errors/RestoreEventDataStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEventDataStore(UpdateEventDataStoreOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Updates an event data store. The required EventDataStore value is an ARN or the ID portion of the ARN. Other parameters are optional, but at least one optional parameter must be specified, or CloudTrail throws an error. RetentionPeriod is in days, and valid values are integers between 7 and 3653 if the BillingMode is set to EXTENDABLE_RETENTION_PRICING, or between 7 and 2557 if BillingMode is set to FIXED_RETENTION_PRICING. By default, TerminationProtection is enabled. For event data stores for CloudTrail events, AdvancedEventSelectors includes or excludes management, data, or network activity events in your event data store. For more information about AdvancedEventSelectors, see AdvancedEventSelectors. For event data stores for CloudTrail Insights events, Config configuration items, Audit Manager evidence, or non-Amazon Web Services events, AdvancedEventSelectors includes events of that type in your event data s

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventDataStores.UpdateEventDataStore(new UpdateEventDataStoreOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEventDataStore.CloudTrail20131101UpdateEventDataStore,
    });
}
catch (ApiException<UpdateEventDataStoreError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventDataStoreOperationRequest](src/AmazonCloudtrail/Requests/EventDataStores/UpdateEventDataStoreOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[UpdateEventDataStoreError](src/AmazonCloudtrail/Errors/UpdateEventDataStoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Events

> Source: [Events](src/AmazonCloudtrail/Api/Events.cs)

<details>
<summary><code>Task LookupEvents(LookupEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Looks up management events or CloudTrail Insights events that are captured by CloudTrail. You can look up events that occurred in a Region within the last 90 days. LookupEvents returns recent Insights events for trails that enable Insights. To view Insights events for an event data store, you can run queries on your Insights event data store, and you can also view the Lake dashboard for Insights. Lookup supports the following attributes for management events: Amazon Web Services access key Event ID Event name Event source Read only Resource name Resource type User name Lookup supports the following attributes for Insights events: Event ID Event name Event source All attributes are optional. The default number of results returned is 50, with a maximum of 50 possible. The response includes a token that you can use to get the next page of results. The rate of lookup requests is limited to two per second, per account, per Region. If this limit is exceeded, a throttling error occurs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Events.LookupEvents(new LookupEventsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailEventsApi.CloudTrail20131101LookupEvents,
    });
}
catch (ApiException<LookupEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LookupEventsOperationRequest](src/AmazonCloudtrail/Requests/Events/LookupEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[LookupEventsError](src/AmazonCloudtrail/Errors/LookupEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Import

> Source: [Import](src/AmazonCloudtrail/Api/Import.cs)

<details>
<summary><code>Task GetImport(GetImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns information about a specific import.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Import.GetImport(new GetImportOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailImportApi.CloudTrail20131101GetImport,
    });
}
catch (ApiException<GetImportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImportOperationRequest](src/AmazonCloudtrail/Requests/Import/GetImportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetImportError](src/AmazonCloudtrail/Errors/GetImportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListImports(ListImportsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns information on all imports, or a select set of imports by ImportStatus or Destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Import.ListImports(new ListImportsOperationRequest
    {
        XAmzTarget = XAmzTargetListImports.CloudTrail20131101ListImports,
    });
}
catch (ApiException<ListImportsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportsOperationRequest](src/AmazonCloudtrail/Requests/Import/ListImportsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListImportsError](src/AmazonCloudtrail/Errors/ListImportsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartImport(StartImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Starts an import of logged trail events from a source S3 bucket to a destination event data store. By default, CloudTrail only imports events contained in the S3 bucket's CloudTrail prefix and the prefixes inside the CloudTrail prefix, and does not check prefixes for other Amazon Web Services services. If you want to import CloudTrail events contained in another prefix, you must include the prefix in the S3LocationUri. For more considerations about importing trail events, see Considerations for copying trail events in the CloudTrail User Guide. When you start a new import, the Destinations and ImportSource parameters are required. Before starting a new import, disable any access control lists (ACLs) attached to the source S3 bucket. For more information about disabling ACLs, see Controlling ownership of objects and disabling ACLs for your bucket. When you retry an import, the ImportID parameter is required. If th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Import.StartImport(new StartImportOperationRequest
    {
        XAmzTarget = XAmzTargetStartImport.CloudTrail20131101StartImport,
    });
}
catch (ApiException<StartImportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartImportOperationRequest](src/AmazonCloudtrail/Requests/Import/StartImportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StartImportError](src/AmazonCloudtrail/Errors/StartImportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopImport(StopImportOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Stops a specified import.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Import.StopImport(new StopImportOperationRequest
    {
        XAmzTarget = XAmzTargetStopImport.CloudTrail20131101StopImport,
    });
}
catch (ApiException<StopImportError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopImportOperationRequest](src/AmazonCloudtrail/Requests/Import/StopImportOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StopImportError](src/AmazonCloudtrail/Errors/StopImportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudtrail/Api/Operations.cs)

<details>
<summary><code>Task DeregisterOrganizationDelegatedAdmin(DeregisterOrganizationDelegatedAdminOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes CloudTrail delegated administrator permissions from a member account in an organization.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeregisterOrganizationDelegatedAdmin(
        new DeregisterOrganizationDelegatedAdminOperationRequest
        {
            XAmzTarget = XAmzTargetDeregisterOrganizationDelegatedAdmin.CloudTrail20131101DeregisterOrganizationDelegatedAdmin,
        });
}
catch (ApiException<DeregisterOrganizationDelegatedAdminError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterOrganizationDelegatedAdminOperationRequest](src/AmazonCloudtrail/Requests/Operations/DeregisterOrganizationDelegatedAdminOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DeregisterOrganizationDelegatedAdminError](src/AmazonCloudtrail/Errors/DeregisterOrganizationDelegatedAdminError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableFederation(DisableFederationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Disables Lake query federation on the specified event data store. When you disable federation, CloudTrail disables the integration with Glue, Lake Formation, and Amazon Athena. After disabling Lake query federation, you can no longer query your event data in Amazon Athena. No CloudTrail Lake data is deleted when you disable federation and you can continue to run queries in CloudTrail Lake.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DisableFederation(new DisableFederationOperationRequest
    {
        XAmzTarget = XAmzTargetDisableFederation.CloudTrail20131101DisableFederation,
    });
}
catch (ApiException<DisableFederationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableFederationOperationRequest](src/AmazonCloudtrail/Requests/Operations/DisableFederationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DisableFederationError](src/AmazonCloudtrail/Errors/DisableFederationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableFederation(EnableFederationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Enables Lake query federation on the specified event data store. Federating an event data store lets you view the metadata associated with the event data store in the Glue Data Catalog and run SQL queries against your event data using Amazon Athena. The table metadata stored in the Glue Data Catalog lets the Athena query engine know how to find, read, and process the data that you want to query. When you enable Lake query federation, CloudTrail creates a managed database named aws:cloudtrail (if the database doesn't already exist) and a managed federated table in the Glue Data Catalog. The event data store ID is used for the table name. CloudTrail registers the role ARN and event data store in Lake Formation, the service responsible for allowing fine-grained access control of the federated resources in the Glue Data Catalog. For more information about Lake query federation, see Federate an event data store.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.EnableFederation(new EnableFederationOperationRequest
    {
        XAmzTarget = XAmzTargetEnableFederation.CloudTrail20131101EnableFederation,
    });
}
catch (ApiException<EnableFederationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableFederationOperationRequest](src/AmazonCloudtrail/Requests/Operations/EnableFederationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[EnableFederationError](src/AmazonCloudtrail/Errors/EnableFederationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEventConfiguration(GetEventConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the current event configuration settings for the specified event data store or trail. The response includes maximum event size configuration, the context key selectors configured for the event data store, and any aggregation settings configured for the trail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetEventConfiguration(new GetEventConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetGetEventConfiguration.CloudTrail20131101GetEventConfiguration,
    });
}
catch (ApiException<GetEventConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventConfigurationOperationRequest](src/AmazonCloudtrail/Requests/Operations/GetEventConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetEventConfigurationError](src/AmazonCloudtrail/Errors/GetEventConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetEventSelectors(GetEventSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the settings for the event selectors that you configured for your trail. The information returned for your event selectors includes the following: If your event selector includes read-only events, write-only events, or all events. This applies to management events, data events, and network activity events. If your event selector includes management events. If your event selector includes network activity events, the event sources for which you are logging network activity events. If your event selector includes data events, the resources on which you are logging data events. For more information about logging management, data, and network activity events, see the following topics in the CloudTrail User Guide: Logging management events Logging data events Logging network activity events

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetEventSelectors(new GetEventSelectorsOperationRequest
    {
        XAmzTarget = XAmzTargetGetEventSelectors.CloudTrail20131101GetEventSelectors,
    });
}
catch (ApiException<GetEventSelectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetEventSelectorsOperationRequest](src/AmazonCloudtrail/Requests/Operations/GetEventSelectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetEventSelectorsError](src/AmazonCloudtrail/Errors/GetEventSelectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetInsightSelectors(GetInsightSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the settings for the Insights event selectors that you configured for your trail or event data store. GetInsightSelectors shows if CloudTrail Insights logging is enabled and which Insights types are configured with corresponding event categories. If you run GetInsightSelectors on a trail or event data store that does not have Insights events enabled, the operation throws the exception InsightNotEnabledException Specify either the EventDataStore parameter to get Insights event selectors for an event data store, or the TrailName parameter to the get Insights event selectors for a trail. You cannot specify these parameters together. For more information, see Working with CloudTrail Insights in the CloudTrail User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetInsightSelectors(new GetInsightSelectorsOperationRequest
    {
        XAmzTarget = XAmzTargetGetInsightSelectors.CloudTrail20131101GetInsightSelectors,
    });
}
catch (ApiException<GetInsightSelectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetInsightSelectorsOperationRequest](src/AmazonCloudtrail/Requests/Operations/GetInsightSelectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetInsightSelectorsError](src/AmazonCloudtrail/Errors/GetInsightSelectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetQueryResults(GetQueryResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Gets event data results of a query. You must specify the QueryID value returned by the StartQuery operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetQueryResults(new GetQueryResultsOperationRequest
    {
        XAmzTarget = XAmzTargetGetQueryResults.CloudTrail20131101GetQueryResults,
    });
}
catch (ApiException<GetQueryResultsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetQueryResultsOperationRequest](src/AmazonCloudtrail/Requests/Operations/GetQueryResultsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetQueryResultsError](src/AmazonCloudtrail/Errors/GetQueryResultsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTrailStatus(GetTrailStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a JSON-formatted list of information about the specified trail. Fields include information on delivery errors, Amazon SNS and Amazon S3 errors, and start and stop logging times for each trail. This operation returns trail status from a single Region. To return trail status from all Regions, you must call the operation on each Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTrailStatus(new GetTrailStatusOperationRequest
    {
        XAmzTarget = XAmzTargetGetTrailStatus.CloudTrail20131101GetTrailStatus,
    });
}
catch (ApiException<GetTrailStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrailStatusOperationRequest](src/AmazonCloudtrail/Requests/Operations/GetTrailStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetTrailStatusError](src/AmazonCloudtrail/Errors/GetTrailStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListImportFailures(ListImportFailuresOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns a list of failures for the specified import.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListImportFailures(new ListImportFailuresOperationRequest
    {
        XAmzTarget = XAmzTargetListImportFailures.CloudTrail20131101ListImportFailures,
    });
}
catch (ApiException<ListImportFailuresError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListImportFailuresOperationRequest](src/AmazonCloudtrail/Requests/Operations/ListImportFailuresOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListImportFailuresError](src/AmazonCloudtrail/Errors/ListImportFailuresError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInsightsData(ListInsightsDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Insights events generated on a trail that logs data events. You can list Insights events that occurred in a Region within the last 90 days. ListInsightsData supports the following Dimensions for Insights events: Event ID Event name Event source All dimensions are optional. The default number of results returned is 50, with a maximum of 50 possible. The response includes a token that you can use to get the next page of results. The rate of ListInsightsData requests is limited to two per second, per account, per Region. If this limit is exceeded, a throttling error occurs. For data event Insights on organization trails, only the management account and delegated administrator accounts can call ListInsightsData. For these callers, the API returns Insights events only for the caller's own account. Member accounts cannot call this API on organization trails.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListInsightsData(new ListInsightsDataOperationRequest
    {
        XAmzTarget = XAmzTargetListInsightsData.CloudTrail20131101ListInsightsData,
    });
}
catch (ApiException<ListInsightsDataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInsightsDataOperationRequest](src/AmazonCloudtrail/Requests/Operations/ListInsightsDataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListInsightsDataError](src/AmazonCloudtrail/Errors/ListInsightsDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListInsightsMetricData(ListInsightsMetricDataOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Insights metrics data for trails that have enabled Insights. The request must include the EventSource, EventName, and InsightType parameters. If the InsightType is set to ApiErrorRateInsight, the request must also include the ErrorCode parameter. The following are the available time periods for ListInsightsMetricData. Each cutoff is inclusive. Data points with a period of 60 seconds (1-minute) are available for 15 days. Data points with a period of 300 seconds (5-minute) are available for 63 days. Data points with a period of 3600 seconds (1 hour) are available for 90 days. To use ListInsightsMetricData operation, you must have the following permissions: If ListInsightsMetricData is invoked with TrailName parameter, access to the ListInsightsMetricData API operation is linked to the cloudtrail:LookupEvents action and cloudtrail:ListInsightsData. To use this operation, you must have permissions to perform the cloudtrail:LookupEvents and cloudtrail:ListInsightsData action on the specific trail. If ListInsightsMetricData is invoked without TrailName parameter, access to the ListInsightsMetricData API operation is linked to the cloudtrail:LookupEvents action only. To use this o

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListInsightsMetricData(new ListInsightsMetricDataOperationRequest
    {
        XAmzTarget = XAmzTargetListInsightsMetricData.CloudTrail20131101ListInsightsMetricData,
    });
}
catch (ApiException<ListInsightsMetricDataError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListInsightsMetricDataOperationRequest](src/AmazonCloudtrail/Requests/Operations/ListInsightsMetricDataOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListInsightsMetricDataError](src/AmazonCloudtrail/Errors/ListInsightsMetricDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPublicKeys(ListPublicKeysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all public keys whose private keys were used to sign the digest files within the specified time range. The public key is needed to validate digest files that were signed with its corresponding private key. CloudTrail uses different private and public key pairs per Region. Each digest file is signed with a private key unique to its Region. When you validate a digest file from a specific Region, you must look in the same Region for its corresponding public key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPublicKeys(new ListPublicKeysOperationRequest
    {
        XAmzTarget = XAmzTargetListPublicKeys.CloudTrail20131101ListPublicKeys,
    });
}
catch (ApiException<ListPublicKeysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPublicKeysOperationRequest](src/AmazonCloudtrail/Requests/Operations/ListPublicKeysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListPublicKeysError](src/AmazonCloudtrail/Errors/ListPublicKeysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task LookupEvents2(LookupEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Looks up management events or CloudTrail Insights events that are captured by CloudTrail. You can look up events that occurred in a Region within the last 90 days. LookupEvents returns recent Insights events for trails that enable Insights. To view Insights events for an event data store, you can run queries on your Insights event data store, and you can also view the Lake dashboard for Insights. Lookup supports the following attributes for management events: Amazon Web Services access key Event ID Event name Event source Read only Resource name Resource type User name Lookup supports the following attributes for Insights events: Event ID Event name Event source All attributes are optional. The default number of results returned is 50, with a maximum of 50 possible. The response includes a token that you can use to get the next page of results. The rate of lookup requests is limited to two per second, per account, per Region. If this limit is exceeded, a throttling error occurs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.LookupEvents2(new LookupEvents2Request
    {
        XAmzTarget = XAmzTargetAwsCloudTrailEventsApi.CloudTrail20131101LookupEvents,
    });
}
catch (ApiException<LookupEvents2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LookupEvents2Request](src/AmazonCloudtrail/Requests/Operations/LookupEvents2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[LookupEvents2Error](src/AmazonCloudtrail/Errors/LookupEvents2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PutAuditEventsResponse&gt; PutAuditEvents(PutAuditEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Ingests your application events into CloudTrail Lake. A required parameter, auditEvents, accepts the JSON records (also called payload) of events that you want CloudTrail to ingest. You can add up to 100 of these events (or up to 1 MB) per PutAuditEvents request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.PutAuditEvents(new PutAuditEventsOperationRequest
    {
        ChannelArn = "some example string",
    });
    // TODO: Handle 'response' of type PutAuditEventsResponse
}
catch (ApiException<PutAuditEventsError> ex)
{
    if (ex.Error.TryGetChannelInsufficientPermission(out var error))
    {
        // TODO: Handle 'error' of type ChannelInsufficientPermission
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutAuditEventsOperationRequest](src/AmazonCloudtrail/Requests/Operations/PutAuditEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PutAuditEventsResponse](src/AmazonCloudtrail/Models/PutAuditEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[PutAuditEventsError](src/AmazonCloudtrail/Errors/PutAuditEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutEventConfiguration(PutEventConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the event configuration settings for the specified event data store or trail. This operation supports updating the maximum event size, adding or modifying context key selectors for event data store, and configuring aggregation settings for the trail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutEventConfiguration(new PutEventConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetPutEventConfiguration.CloudTrail20131101PutEventConfiguration,
    });
}
catch (ApiException<PutEventConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEventConfigurationOperationRequest](src/AmazonCloudtrail/Requests/Operations/PutEventConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[PutEventConfigurationError](src/AmazonCloudtrail/Errors/PutEventConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutEventSelectors(PutEventSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures event selectors (also referred to as basic event selectors) or advanced event selectors for your trail. You can use either AdvancedEventSelectors or EventSelectors, but not both. If you apply AdvancedEventSelectors to a trail, any existing EventSelectors are overwritten. You can use AdvancedEventSelectors to log management events, data events for all resource types, and network activity events. You can use EventSelectors to log management events and data events for the following resource types: AWS::DynamoDB::Table AWS::Lambda::Function AWS::S3::Object You can't use EventSelectors to log network activity events. If you want your trail to log Insights events, be sure the event selector or advanced event selector enables logging of the Insights event types you want configured for your trail. For more information about logging Insights events, see Working with CloudTrail Insights in the CloudTrail User Guide. By default, trails created without specific event selectors are configured to log all read and write management events, and no data events or network activity events. When an event occurs in your account, CloudTrail evaluates the event selectors or advanced event selec

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutEventSelectors(new PutEventSelectorsOperationRequest
    {
        XAmzTarget = XAmzTargetPutEventSelectors.CloudTrail20131101PutEventSelectors,
    });
}
catch (ApiException<PutEventSelectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEventSelectorsOperationRequest](src/AmazonCloudtrail/Requests/Operations/PutEventSelectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[PutEventSelectorsError](src/AmazonCloudtrail/Errors/PutEventSelectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutInsightSelectors(PutInsightSelectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lets you enable Insights event logging on specific event categories by specifying the Insights selectors that you want to enable on an existing trail or event data store. You also use PutInsightSelectors to turn off Insights event logging, by passing an empty list of Insights types. The valid Insights event types are ApiErrorRateInsight and ApiCallRateInsight, and valid EventCategories are Management and Data. Insights on data events are not supported on event data stores. For event data stores, you can only enable Insights on management events. To enable Insights on an event data store, you must specify the ARNs (or ID suffix of the ARNs) for the source event data store (EventDataStore) and the destination event data store (InsightsDestination). The source event data store logs management events and enables Insights. The destination event data store logs Insights events based upon the management event activity of the source event data store. The source and destination event data stores must belong to the same Amazon Web Services account. To log Insights events for a trail, you must specify the name (TrailName) of the CloudTrail trail for which you want to change or add Insights se

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutInsightSelectors(new PutInsightSelectorsOperationRequest
    {
        XAmzTarget = XAmzTargetPutInsightSelectors.CloudTrail20131101PutInsightSelectors,
    });
}
catch (ApiException<PutInsightSelectorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutInsightSelectorsOperationRequest](src/AmazonCloudtrail/Requests/Operations/PutInsightSelectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[PutInsightSelectorsError](src/AmazonCloudtrail/Errors/PutInsightSelectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterOrganizationDelegatedAdmin(RegisterOrganizationDelegatedAdminOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers an organization’s member account as the CloudTrail delegated administrator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RegisterOrganizationDelegatedAdmin(new RegisterOrganizationDelegatedAdminOperationRequest
    {
        XAmzTarget = XAmzTargetRegisterOrganizationDelegatedAdmin.CloudTrail20131101RegisterOrganizationDelegatedAdmin,
    });
}
catch (ApiException<RegisterOrganizationDelegatedAdminError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterOrganizationDelegatedAdminOperationRequest](src/AmazonCloudtrail/Requests/Operations/RegisterOrganizationDelegatedAdminOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[RegisterOrganizationDelegatedAdminError](src/AmazonCloudtrail/Errors/RegisterOrganizationDelegatedAdminError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SearchSampleQueries(SearchSampleQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Searches sample queries and returns a list of sample queries that are sorted by relevance. To search for sample queries, provide a natural language SearchPhrase in English.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SearchSampleQueries(new SearchSampleQueriesOperationRequest
    {
        XAmzTarget = XAmzTargetSearchSampleQueries.CloudTrail20131101SearchSampleQueries,
    });
}
catch (ApiException<SearchSampleQueriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchSampleQueriesOperationRequest](src/AmazonCloudtrail/Requests/Operations/SearchSampleQueriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[SearchSampleQueriesError](src/AmazonCloudtrail/Errors/SearchSampleQueriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartDashboardRefresh(StartDashboardRefreshOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Starts a refresh of the specified dashboard. Each time a dashboard is refreshed, CloudTrail runs queries to populate the dashboard's widgets. CloudTrail must be granted permissions to run the StartQuery operation on your behalf. To provide permissions, run the PutResourcePolicy operation to attach a resource-based policy to each event data store. For more information, see Example: Allow CloudTrail to run queries to populate a dashboard in the CloudTrail User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartDashboardRefresh(new StartDashboardRefreshOperationRequest
    {
        XAmzTarget = XAmzTargetStartDashboardRefresh.CloudTrail20131101StartDashboardRefresh,
    });
}
catch (ApiException<StartDashboardRefreshError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartDashboardRefreshOperationRequest](src/AmazonCloudtrail/Requests/Operations/StartDashboardRefreshOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StartDashboardRefreshError](src/AmazonCloudtrail/Errors/StartDashboardRefreshError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartEventDataStoreIngestion(StartEventDataStoreIngestionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Starts the ingestion of live events on an event data store specified as either an ARN or the ID portion of the ARN. To start ingestion, the event data store Status must be STOPPED_INGESTION and the eventCategory must be Management, Data, NetworkActivity, or ConfigurationItem.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartEventDataStoreIngestion(new StartEventDataStoreIngestionOperationRequest
    {
        XAmzTarget = XAmzTargetStartEventDataStoreIngestion.CloudTrail20131101StartEventDataStoreIngestion,
    });
}
catch (ApiException<StartEventDataStoreIngestionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartEventDataStoreIngestionOperationRequest](src/AmazonCloudtrail/Requests/Operations/StartEventDataStoreIngestionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StartEventDataStoreIngestionError](src/AmazonCloudtrail/Errors/StartEventDataStoreIngestionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartLogging(StartLoggingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the recording of Amazon Web Services API calls and log file delivery for a trail. For a trail that is enabled in all Regions, this operation must be called from the Region in which the trail was created. This operation cannot be called on the shadow trails (replicated trails in other Regions) of a trail that is enabled in all Regions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartLogging(new StartLoggingOperationRequest
    {
        XAmzTarget = XAmzTargetStartLogging.CloudTrail20131101StartLogging,
    });
}
catch (ApiException<StartLoggingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartLoggingOperationRequest](src/AmazonCloudtrail/Requests/Operations/StartLoggingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StartLoggingError](src/AmazonCloudtrail/Errors/StartLoggingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopEventDataStoreIngestion(StopEventDataStoreIngestionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Stops the ingestion of live events on an event data store specified as either an ARN or the ID portion of the ARN. To stop ingestion, the event data store Status must be ENABLED and the eventCategory must be Management, Data, NetworkActivity, or ConfigurationItem.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StopEventDataStoreIngestion(new StopEventDataStoreIngestionOperationRequest
    {
        XAmzTarget = XAmzTargetStopEventDataStoreIngestion.CloudTrail20131101StopEventDataStoreIngestion,
    });
}
catch (ApiException<StopEventDataStoreIngestionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopEventDataStoreIngestionOperationRequest](src/AmazonCloudtrail/Requests/Operations/StopEventDataStoreIngestionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StopEventDataStoreIngestionError](src/AmazonCloudtrail/Errors/StopEventDataStoreIngestionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopLogging(StopLoggingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Suspends the recording of Amazon Web Services API calls and log file delivery for the specified trail. Under most circumstances, there is no need to use this action. You can update a trail without stopping it first. This action is the only way to stop recording. For a trail enabled in all Regions, this operation must be called from the Region in which the trail was created, or an InvalidHomeRegionException will occur. This operation cannot be called on the shadow trails (replicated trails in other Regions) of a trail enabled in all Regions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StopLogging(new StopLoggingOperationRequest
    {
        XAmzTarget = XAmzTargetStopLogging.CloudTrail20131101StopLogging,
    });
}
catch (ApiException<StopLoggingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopLoggingOperationRequest](src/AmazonCloudtrail/Requests/Operations/StopLoggingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StopLoggingError](src/AmazonCloudtrail/Errors/StopLoggingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## QueryApi

> Source: [QueryApi](src/AmazonCloudtrail/Api/QueryApi.cs)

<details>
<summary><code>Task CancelQuery(CancelQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Cancels a query if the query is not in a terminated state, such as CANCELLED, FAILED, TIMED_OUT, or FINISHED. You must specify an ARN value for EventDataStore. The ID of the query that you want to cancel is also required. When you run CancelQuery, the query status might show as CANCELLED even if the operation is not yet finished.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryApi.CancelQuery(new CancelQueryOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailQueryApi.CloudTrail20131101CancelQuery,
    });
}
catch (ApiException<CancelQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelQueryOperationRequest](src/AmazonCloudtrail/Requests/QueryApi/CancelQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[CancelQueryError](src/AmazonCloudtrail/Errors/CancelQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeQuery(DescribeQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns metadata about a query, including query run time in milliseconds, number of events scanned and matched, and query status. If the query results were delivered to an S3 bucket, the response also provides the S3 URI and the delivery status. You must specify either QueryId or QueryAlias. Specifying the QueryAlias parameter returns information about the last query run for the alias. You can provide RefreshId along with QueryAlias to view the query results of a dashboard query for the specified RefreshId.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryApi.DescribeQuery(new DescribeQueryOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeQuery.CloudTrail20131101DescribeQuery,
    });
}
catch (ApiException<DescribeQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeQueryOperationRequest](src/AmazonCloudtrail/Requests/QueryApi/DescribeQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DescribeQueryError](src/AmazonCloudtrail/Errors/DescribeQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GenerateQuery(GenerateQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Generates a query from a natural language prompt. This operation uses generative artificial intelligence (generative AI) to produce a ready-to-use SQL query from the prompt. The prompt can be a question or a statement about the event data in your event data store. For example, you can enter prompts like "What are my top errors in the past month?" and “Give me a list of users that used SNS.” The prompt must be in English. For information about limitations, permissions, and supported Regions, see Create CloudTrail Lake queries from natural language prompts in the CloudTrail user guide. Do not include any personally identifying, confidential, or sensitive information in your prompts. This feature uses generative AI large language models (LLMs); we recommend double-checking the LLM response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryApi.GenerateQuery(new GenerateQueryOperationRequest
    {
        XAmzTarget = XAmzTargetGenerateQuery.CloudTrail20131101GenerateQuery,
    });
}
catch (ApiException<GenerateQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GenerateQueryOperationRequest](src/AmazonCloudtrail/Requests/QueryApi/GenerateQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GenerateQueryError](src/AmazonCloudtrail/Errors/GenerateQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListQueries(ListQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Returns a list of queries and query statuses for the past seven days. You must specify an ARN value for EventDataStore. Optionally, to shorten the list of results, you can specify a time range, formatted as timestamps, by adding StartTime and EndTime parameters, and a QueryStatus value. Valid values for QueryStatus include QUEUED, RUNNING, FINISHED, FAILED, TIMED_OUT, or CANCELLED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryApi.ListQueries(new ListQueriesOperationRequest
    {
        XAmzTarget = XAmzTargetListQueries.CloudTrail20131101ListQueries,
    });
}
catch (ApiException<ListQueriesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListQueriesOperationRequest](src/AmazonCloudtrail/Requests/QueryApi/ListQueriesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListQueriesError](src/AmazonCloudtrail/Errors/ListQueriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartQuery(StartQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

CloudTrail Lake will no longer be open to new customers starting May 31, 2026. If you would like to use CloudTrail Lake, sign up prior to that date. Existing customers can continue to use the service as normal. For more information, see CloudTrail Lake availability change. Starts a CloudTrail Lake query. Use the QueryStatement parameter to provide your SQL query, enclosed in single quotation marks. Use the optional DeliveryS3Uri parameter to deliver the query results to an S3 bucket. StartQuery requires you specify either the QueryStatement parameter, or a QueryAlias and any QueryParameters. In the current release, the QueryAlias and QueryParameters parameters are used only for the queries that populate the CloudTrail Lake dashboards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.QueryApi.StartQuery(new StartQueryOperationRequest
    {
        XAmzTarget = XAmzTargetStartQuery.CloudTrail20131101StartQuery,
    });
}
catch (ApiException<StartQueryError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartQueryOperationRequest](src/AmazonCloudtrail/Requests/QueryApi/StartQueryOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[StartQueryError](src/AmazonCloudtrail/Errors/StartQueryError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ResourcePolicy

> Source: [ResourcePolicy](src/AmazonCloudtrail/Api/ResourcePolicy.cs)

<details>
<summary><code>Task DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the resource-based policy attached to the CloudTrail event data store, dashboard, or channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicy.DeleteResourcePolicy(new DeleteResourcePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailResourcePolicyApi.CloudTrail20131101DeleteResourcePolicy,
    });
}
catch (ApiException<DeleteResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourcePolicyOperationRequest](src/AmazonCloudtrail/Requests/ResourcePolicy/DeleteResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DeleteResourcePolicyError](src/AmazonCloudtrail/Errors/DeleteResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetResourcePolicy(GetResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the JSON text of the resource-based policy document attached to the CloudTrail event data store, dashboard, or channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicy.GetResourcePolicy(new GetResourcePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetGetResourcePolicy.CloudTrail20131101GetResourcePolicy,
    });
}
catch (ApiException<GetResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetResourcePolicyOperationRequest](src/AmazonCloudtrail/Requests/ResourcePolicy/GetResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetResourcePolicyError](src/AmazonCloudtrail/Errors/GetResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Attaches a resource-based permission policy to a CloudTrail event data store, dashboard, or channel. For more information about resource-based policies, see CloudTrail resource-based policy examples in the CloudTrail User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ResourcePolicy.PutResourcePolicy(new PutResourcePolicyOperationRequest
    {
        XAmzTarget = XAmzTargetPutResourcePolicy.CloudTrail20131101PutResourcePolicy,
    });
}
catch (ApiException<PutResourcePolicyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutResourcePolicyOperationRequest](src/AmazonCloudtrail/Requests/ResourcePolicy/PutResourcePolicyOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[PutResourcePolicyError](src/AmazonCloudtrail/Errors/PutResourcePolicyError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TagApi

> Source: [TagApi](src/AmazonCloudtrail/Api/TagApi.cs)

<details>
<summary><code>Task AddTags(AddTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds one or more tags to a trail, event data store, dashboard, or channel, up to a limit of 50. Overwrites an existing tag's value when a new value is specified for an existing tag key. Tag key names must be unique; you cannot have two keys with the same name but different values. If you specify a key without a value, the tag will be created with the specified key and a value of null. You can tag a trail or event data store that applies to all Amazon Web Services Regions only from the Region in which the trail or event data store was created (also known as its home Region).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.AddTags(new AddTagsOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailTagApi.CloudTrail20131101AddTags,
    });
}
catch (ApiException<AddTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsOperationRequest](src/AmazonCloudtrail/Requests/TagApi/AddTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[AddTagsError](src/AmazonCloudtrail/Errors/AddTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTags(ListTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags for the specified trails, event data stores, dashboards, or channels in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.ListTags(new ListTagsOperationRequest
    {
        XAmzTarget = XAmzTargetListTags.CloudTrail20131101ListTags,
    });
}
catch (ApiException<ListTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsOperationRequest](src/AmazonCloudtrail/Requests/TagApi/ListTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListTagsError](src/AmazonCloudtrail/Errors/ListTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTags(RemoveTagsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified tags from a trail, event data store, dashboard, or channel.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.RemoveTags(new RemoveTagsOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveTags.CloudTrail20131101RemoveTags,
    });
}
catch (ApiException<RemoveTagsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsOperationRequest](src/AmazonCloudtrail/Requests/TagApi/RemoveTagsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsError](src/AmazonCloudtrail/Errors/RemoveTagsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Trails

> Source: [Trails](src/AmazonCloudtrail/Api/Trails.cs)

<details>
<summary><code>Task CreateTrail(CreateTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a trail that specifies the settings for delivery of log data to an Amazon S3 bucket.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Trails.CreateTrail(new CreateTrailOperationRequest
    {
        XAmzTarget = XAmzTargetAwsCloudTrailTrailsApi.CloudTrail20131101CreateTrail,
    });
}
catch (ApiException<CreateTrailError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTrailOperationRequest](src/AmazonCloudtrail/Requests/Trails/CreateTrailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[CreateTrailError](src/AmazonCloudtrail/Errors/CreateTrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTrail(DeleteTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a trail. This operation must be called from the Region in which the trail was created. DeleteTrail cannot be called on the shadow trails (replicated trails in other Regions) of a trail that is enabled in all Regions. While deleting a CloudTrail trail is an irreversible action, CloudTrail does not delete log files in the Amazon S3 bucket for that trail, the Amazon S3 bucket itself, or the CloudWatchlog group to which the trail delivers events. Deleting a multi-Region trail will stop logging of events in all Amazon Web Services Regions enabled in your Amazon Web Services account. Deleting a single-Region trail will stop logging of events in that Region only. It will not stop logging of events in other Regions even if the trails in those other Regions have identical names to the deleted trail. For information about account closure and deletion of CloudTrail trails, see https://docs.aws.amazon.com/awscloudtrail/latest/userguide/cloudtrail-account-closure.html.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Trails.DeleteTrail(new DeleteTrailOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTrail.CloudTrail20131101DeleteTrail,
    });
}
catch (ApiException<DeleteTrailError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTrailOperationRequest](src/AmazonCloudtrail/Requests/Trails/DeleteTrailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DeleteTrailError](src/AmazonCloudtrail/Errors/DeleteTrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTrails(DescribeTrailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves settings for one or more trails associated with the current Region for your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Trails.DescribeTrails(new DescribeTrailsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTrails.CloudTrail20131101DescribeTrails,
    });
}
catch (ApiException<DescribeTrailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTrailsOperationRequest](src/AmazonCloudtrail/Requests/Trails/DescribeTrailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[DescribeTrailsError](src/AmazonCloudtrail/Errors/DescribeTrailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTrail(GetTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns settings information for a specified trail.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Trails.GetTrail(new GetTrailOperationRequest
    {
        XAmzTarget = XAmzTargetGetTrail.CloudTrail20131101GetTrail,
    });
}
catch (ApiException<GetTrailError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrailOperationRequest](src/AmazonCloudtrail/Requests/Trails/GetTrailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[GetTrailError](src/AmazonCloudtrail/Errors/GetTrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTrails(ListTrailsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists trails that are in the current account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Trails.ListTrails(new ListTrailsOperationRequest
    {
        XAmzTarget = XAmzTargetListTrails.CloudTrail20131101ListTrails,
    });
}
catch (ApiException<ListTrailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTrailsOperationRequest](src/AmazonCloudtrail/Requests/Trails/ListTrailsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[ListTrailsError](src/AmazonCloudtrail/Errors/ListTrailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTrail(UpdateTrailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates trail settings that control what events you are logging, and how to handle log files. Changes to a trail do not require stopping the CloudTrail service. Use this action to designate an existing bucket for log delivery. If the existing bucket has previously been a target for CloudTrail log files, an IAM policy exists for the bucket. UpdateTrail must be called from the Region in which the trail was created; otherwise, an InvalidHomeRegionException is thrown.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Trails.UpdateTrail(new UpdateTrailOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTrail.CloudTrail20131101UpdateTrail,
    });
}
catch (ApiException<UpdateTrailError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTrailOperationRequest](src/AmazonCloudtrail/Requests/Trails/UpdateTrailOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudtrail/Core/Exceptions/ApiException.cs)&lt;[UpdateTrailError](src/AmazonCloudtrail/Errors/UpdateTrailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

