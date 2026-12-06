using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record StartAssessmentFrameworkShareResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentFrameworkShareRequest")]
    public AssessmentFrameworkShareRequestAwsAuditManagerOperationsApi? AssessmentFrameworkShareRequest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
