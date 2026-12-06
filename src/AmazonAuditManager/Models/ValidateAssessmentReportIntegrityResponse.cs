using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Extensions;
using AmazonAuditManager.Core.Models;

namespace AmazonAuditManager.Models;

public record ValidateAssessmentReportIntegrityResponse
{
    /// <summary>
    /// Specifies whether the signature key is valid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureValid")]
    public bool? SignatureValid { get; init; }

    /// <summary>
    /// The signature algorithm that's used to code sign the assessment report file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureAlgorithm")]
    public string? SignatureAlgorithm { get; init; }

    /// <summary>
    /// The date and time signature that specifies when the assessment report was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureDateTime")]
    public string? SignatureDateTime { get; init; }

    /// <summary>
    /// The unique identifier for the validation signature key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("signatureKeyId")]
    public string? SignatureKeyId { get; init; }

    /// <summary>
    /// Represents any errors that occurred when validating the assessment report.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validationErrors")]
    public IReadOnlyList<string>? ValidationErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidateAssessmentReportIntegrityResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SignatureValid.ValueEquals(other.SignatureValid)
            && SignatureAlgorithm.ValueEquals(other.SignatureAlgorithm)
            && SignatureDateTime.ValueEquals(other.SignatureDateTime)
            && SignatureKeyId.ValueEquals(other.SignatureKeyId)
            && ValidationErrors.ValueEquals(other.ValidationErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SignatureValid);
        hash.AddValue(SignatureAlgorithm);
        hash.AddValue(SignatureDateTime);
        hash.AddValue(SignatureKeyId);
        hash.AddValue(ValidationErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
