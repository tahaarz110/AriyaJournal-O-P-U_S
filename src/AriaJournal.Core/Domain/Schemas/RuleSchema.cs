// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Schemas/RuleSchema.cs
// شماره فایل: 19
// =============================================================================

namespace AriaJournal.Core.Domain.Schemas;

/// <summary>
/// تعریف Schema یک قانون
/// </summary>
public class RuleSchema
{
    /// <summary>
    /// شناسه قانون
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// زمان اجرا (OnLoad, OnChange, OnSave)
    /// </summary>
    public string Trigger { get; set; } = "OnChange";

    /// <summary>
    /// شرط اجرا (Expression)
    /// </summary>
    public string? Condition { get; set; }

    /// <summary>
    /// نوع عمل (Show, Hide, Enable, Disable, Validate, SetValue, Calculate)
    /// </summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>
    /// هدف عمل (شناسه فیلد)
    /// </summary>
    public string? Target { get; set; }

    /// <summary>
    /// مقدار عمل
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// فیلد وابسته (برای OnChange)
    /// </summary>
    public string? DependsOn { get; set; }

    /// <summary>
    /// اولویت اجرا
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Schemas/RuleSchema.cs
// =============================================================================