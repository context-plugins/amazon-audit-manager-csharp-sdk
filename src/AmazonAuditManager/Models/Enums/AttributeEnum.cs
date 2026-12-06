using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AttributeEnum>))]
public sealed class AttributeEnum : OpenStringEnum<AttributeEnum>
{
    private AttributeEnum(string value) : base(value)
    {
    }

    public static readonly AttributeEnum All = new("ALL");

    public static readonly AttributeEnum IsAwsOrgEnabled = new("IS_AWS_ORG_ENABLED");

    public static readonly AttributeEnum SnsTopic = new("SNS_TOPIC");

    public static readonly AttributeEnum DefaultAssessmentReportsDestination = new(
        "DEFAULT_ASSESSMENT_REPORTS_DESTINATION");

    public static readonly AttributeEnum DefaultProcessOwners = new("DEFAULT_PROCESS_OWNERS");

    public static readonly AttributeEnum EvidenceFinderEnablement = new("EVIDENCE_FINDER_ENABLEMENT");

    public static readonly AttributeEnum DeregistrationPolicy = new("DEREGISTRATION_POLICY");

    public static readonly AttributeEnum DefaultExportDestination = new("DEFAULT_EXPORT_DESTINATION");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onIsAwsOrgEnabled,
        Func<TResult> onSnsTopic,
        Func<TResult> onDefaultAssessmentReportsDestination,
        Func<TResult> onDefaultProcessOwners,
        Func<TResult> onEvidenceFinderEnablement,
        Func<TResult> onDeregistrationPolicy,
        Func<TResult> onDefaultExportDestination,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == IsAwsOrgEnabled => onIsAwsOrgEnabled(),
            _ when this == SnsTopic => onSnsTopic(),
            _ when this == DefaultAssessmentReportsDestination => onDefaultAssessmentReportsDestination(),
            _ when this == DefaultProcessOwners => onDefaultProcessOwners(),
            _ when this == EvidenceFinderEnablement => onEvidenceFinderEnablement(),
            _ when this == DeregistrationPolicy => onDeregistrationPolicy(),
            _ when this == DefaultExportDestination => onDefaultExportDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onIsAwsOrgEnabled,
        Action onSnsTopic,
        Action onDefaultAssessmentReportsDestination,
        Action onDefaultProcessOwners,
        Action onEvidenceFinderEnablement,
        Action onDeregistrationPolicy,
        Action onDefaultExportDestination,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == IsAwsOrgEnabled) onIsAwsOrgEnabled();
        else if (this == SnsTopic) onSnsTopic();
        else if (this == DefaultAssessmentReportsDestination) onDefaultAssessmentReportsDestination();
        else if (this == DefaultProcessOwners) onDefaultProcessOwners();
        else if (this == EvidenceFinderEnablement) onEvidenceFinderEnablement();
        else if (this == DeregistrationPolicy) onDeregistrationPolicy();
        else if (this == DefaultExportDestination) onDefaultExportDestination();
        else otherwise(Value);
    }
}
