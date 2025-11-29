// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Schemas/FormSchema.cs
// شماره فایل: 17
// =============================================================================

namespace AriaJournal.Core.Domain.Schemas;

/// <summary>
/// تعریف Schema یک فرم
/// </summary>
public class FormSchema
{
    /// <summary>
    /// شناسه فرم
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// عنوان فارسی
    /// </summary>
    public string TitleFa { get; set; } = string.Empty;

    /// <summary>
    /// جهت نمایش
    /// </summary>
    public string Direction { get; set; } = "rtl";

    /// <summary>
    /// عرض فرم
    /// </summary>
    public int? Width { get; set; }

    /// <summary>
    /// ارتفاع فرم
    /// </summary>
    public int? Height { get; set; }

    /// <summary>
    /// بخش‌های فرم
    /// </summary>
    public List<SectionSchema> Sections { get; set; } = new();

    /// <summary>
    /// دکمه‌های فرم
    /// </summary>
    public List<ActionSchema> Actions { get; set; } = new();

    /// <summary>
    /// قوانین فرم
    /// </summary>
    public List<RuleSchema> Rules { get; set; } = new();
}

/// <summary>
/// تعریف Schema یک بخش از فرم
/// </summary>
public class SectionSchema
{
    /// <summary>
    /// شناسه بخش
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// عنوان فارسی
    /// </summary>
    public string TitleFa { get; set; } = string.Empty;

    /// <summary>
    /// آیا به صورت پیش‌فرض بسته باشد
    /// </summary>
    public bool Collapsed { get; set; }

    /// <summary>
    /// تعداد ستون
    /// </summary>
    public int Columns { get; set; } = 1;

    /// <summary>
    /// فیلدهای بخش
    /// </summary>
    public List<FieldSchema> Fields { get; set; } = new();
}

/// <summary>
/// تعریف Schema یک دکمه
/// </summary>
public class ActionSchema
{
    /// <summary>
    /// شناسه دکمه
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// عنوان فارسی
    /// </summary>
    public string LabelFa { get; set; } = string.Empty;

    /// <summary>
    /// نوع (submit, cancel, ...)
    /// </summary>
    public string Type { get; set; } = "button";

    /// <summary>
    /// استایل (primary, secondary, danger)
    /// </summary>
    public string Style { get; set; } = "secondary";

    /// <summary>
    /// آیکون
    /// </summary>
    public string? Icon { get; set; }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Schemas/FormSchema.cs
// =============================================================================