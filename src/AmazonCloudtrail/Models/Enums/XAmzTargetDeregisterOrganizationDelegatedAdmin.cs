using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterOrganizationDelegatedAdmin>))]
public sealed class XAmzTargetDeregisterOrganizationDelegatedAdmin : OpenStringEnum<XAmzTargetDeregisterOrganizationDelegatedAdmin>
{
    private XAmzTargetDeregisterOrganizationDelegatedAdmin(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterOrganizationDelegatedAdmin CloudTrail20131101DeregisterOrganizationDelegatedAdmin = new(
        "CloudTrail_20131101.DeregisterOrganizationDelegatedAdmin");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101DeregisterOrganizationDelegatedAdmin,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CloudTrail20131101DeregisterOrganizationDelegatedAdmin => onCloudTrail20131101DeregisterOrganizationDelegatedAdmin(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101DeregisterOrganizationDelegatedAdmin, Action<string> otherwise)
    {
        if (this ==
            CloudTrail20131101DeregisterOrganizationDelegatedAdmin) onCloudTrail20131101DeregisterOrganizationDelegatedAdmin();
        else otherwise(Value);
    }
}
