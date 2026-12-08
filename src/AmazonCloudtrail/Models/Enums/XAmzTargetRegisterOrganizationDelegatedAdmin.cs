using System;
using System.Text.Json.Serialization;
using AmazonCloudtrail.Core.Enum;

namespace AmazonCloudtrail.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterOrganizationDelegatedAdmin>))]
public sealed class XAmzTargetRegisterOrganizationDelegatedAdmin : OpenStringEnum<XAmzTargetRegisterOrganizationDelegatedAdmin>
{
    private XAmzTargetRegisterOrganizationDelegatedAdmin(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterOrganizationDelegatedAdmin CloudTrail20131101RegisterOrganizationDelegatedAdmin = new(
        "CloudTrail_20131101.RegisterOrganizationDelegatedAdmin");

    public TResult Match<TResult>(Func<TResult> onCloudTrail20131101RegisterOrganizationDelegatedAdmin,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CloudTrail20131101RegisterOrganizationDelegatedAdmin => onCloudTrail20131101RegisterOrganizationDelegatedAdmin(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudTrail20131101RegisterOrganizationDelegatedAdmin, Action<string> otherwise)
    {
        if (this ==
            CloudTrail20131101RegisterOrganizationDelegatedAdmin) onCloudTrail20131101RegisterOrganizationDelegatedAdmin();
        else otherwise(Value);
    }
}
