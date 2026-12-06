using System;
using System.Text.Json.Serialization;
using AmazonAuditManager.Core.Enum;

namespace AmazonAuditManager.Models.Enums;

/// <summary>
/// The input method for the keyword. SELECT_FROM_LIST is used when mapping a data source for automated evidence. When keywordInputType is SELECT_FROM_LIST, a keyword must be selected to collect automated evidence. For example, this keyword can be a CloudTrail event name, a rule name for Config, a Security Hub CSPM control, or the name of an Amazon Web Services API call. UPLOAD_FILE and INPUT_TEXT are only used when mapping a data source for manual evidence. When keywordInputType is UPLOAD_FILE, a file must be uploaded as manual evidence. When keywordInputType is INPUT_TEXT, text must be entered a
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeywordInputType>))]
public sealed class KeywordInputType : OpenStringEnum<KeywordInputType>
{
    private KeywordInputType(string value) : base(value)
    {
    }

    public static readonly KeywordInputType SelectFromList = new("SELECT_FROM_LIST");

    public static readonly KeywordInputType UploadFile = new("UPLOAD_FILE");

    public static readonly KeywordInputType InputText = new("INPUT_TEXT");

    public TResult Match<TResult>(Func<TResult> onSelectFromList,
        Func<TResult> onUploadFile,
        Func<TResult> onInputText,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SelectFromList => onSelectFromList(),
            _ when this == UploadFile => onUploadFile(),
            _ when this == InputText => onInputText(),
            _ => otherwise(Value)
        };

    public void Match(Action onSelectFromList, Action onUploadFile, Action onInputText, Action<string> otherwise)
    {
        if (this == SelectFromList) onSelectFromList();
        else if (this == UploadFile) onUploadFile();
        else if (this == InputText) onInputText();
        else otherwise(Value);
    }
}
