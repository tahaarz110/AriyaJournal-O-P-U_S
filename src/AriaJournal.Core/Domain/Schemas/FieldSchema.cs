// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Schemas/FieldSchema.cs
// شماره فایل: 18
// =============================================================================

namespace AriaJournal.Core.Domain.Schemas;

/// <summary>
/// تعریف Schema یک فیلد
/// </summary>
public class FieldSchema
{
    /// <summary>
    /// شناسه فیلد
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// عنوان فارسی
    /// </summary>
    public string LabelFa { get; set; } = string.Empty;

    /// <summary>
    /// نوع فیلد
    /// </summary>
    public string Type { get; set; } = "text";

    /// <summary>
    /// آیا اجباری است
    /// </summary>
    public bool Required { get; set; }

    /// <summary>
    /// مقدار پیش‌فرض
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// متن راهنما
    /// </summary>
    public string? Placeholder { get; set; }

    /// <summary>
    /// متن کمکی زیر فیلد
    /// </summary>
    public string? HelpText { get; set; }

    /// <summary>
    /// آیا فقط خواندنی است
    /// </summary>
    public bool ReadOnly { get; set; }

    /// <summary>
    /// آیا غیرفعال است
    /// </summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// آیا پنهان است
    /// </summary>
    public bool Hidden { get; set; }

    /// <summary>
    /// منبع داده (برای select ها)
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// گزینه‌ها (برای select و multiselect)
    /// </summary>
    public List<OptionSchema>? Options { get; set; }

    /// <summary>
    /// تنظیمات اعتبارسنجی
    /// </summary>
    public ValidationSchema? Validation { get; set; }

    /// <summary>
    /// عرض (برای Grid)
    /// </summary>
    public int? Width { get; set; }

    /// <summary>
    /// ستون (برای Grid)
    /// </summary>
    public int? Column { get; set; }

    /// <summary>
    /// تعداد ستون اشغالی
    /// </summary>
    public int? ColumnSpan { get; set; }
}

/// <summary>
/// تعریف Schema گزینه
/// </summary>
public class OptionSchema
{
    /// <summary>
    /// مقدار
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// عنوان فارسی
    /// </summary>
    public string LabelFa { get; set; } = string.Empty;

    /// <summary>
    /// آیکون (اختیاری)
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// رنگ (اختیاری)
    /// </summary>
    public string? Color { get; set; }
}

/// <summary>
/// تعریف Schema اعتبارسنجی
/// </summary>
public class ValidationSchema
{
    /// <summary>
    /// حداقل مقدار (عددی)
    /// </summary>
    public decimal? Min { get; set; }

    /// <summary>
    /// حداکثر مقدار (عددی)
    /// </summary>
    public decimal? Max { get; set; }

    /// <summary>
    /// حداقل طول (متنی)
    /// </summary>
    public int? MinLength { get; set; }

    /// <summary>
    /// حداکثر طول (متنی)
    /// </summary>
    public int? MaxLength { get; set; }

    /// <summary>
    /// الگوی Regex
    /// </summary>
    public string? Pattern { get; set; }

    /// <summary>
    /// پیام خطای فارسی
    /// </summary>
    public string? MessageFa { get; set; }

    /// <summary>
    /// عبارت اعتبارسنجی سفارشی
    /// </summary>
    public string? CustomExpression { get; set; }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Schemas/FieldSchema.cs
// =============================================================================