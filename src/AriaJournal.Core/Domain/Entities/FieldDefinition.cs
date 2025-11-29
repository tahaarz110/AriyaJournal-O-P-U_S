// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Entities/FieldDefinition.cs
// شماره فایل: 9
// =============================================================================

using AriaJournal.Core.Domain.Enums;

namespace AriaJournal.Core.Domain.Entities;

/// <summary>
/// موجودیت تعریف فیلد سفارشی
/// </summary>
public class FieldDefinition
{
    /// <summary>
    /// شناسه یکتا
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// شناسه کاربر مالک
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// نام فیلد (انگلیسی برای کد)
    /// </summary>
    public string FieldName { get; set; } = string.Empty;

    /// <summary>
    /// نام نمایشی (فارسی)
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// نوع فیلد
    /// </summary>
    public FieldType FieldType { get; set; }

    /// <summary>
    /// گزینه‌ها (برای Select و MultiSelect) - JSON Array
    /// </summary>
    public string? Options { get; set; }

    /// <summary>
    /// مقدار پیش‌فرض
    /// </summary>
    public string? DefaultValue { get; set; }

    /// <summary>
    /// آیا اجباری است
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// توضیحات راهنما
    /// </summary>
    public string? HelpText { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// گروه/دسته‌بندی
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// آیا فعال است
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// آیا سیستمی است (قابل حذف نیست)
    /// </summary>
    public bool IsSystem { get; set; }

    /// <summary>
    /// تاریخ ایجاد
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// تاریخ آخرین ویرایش
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    /// <summary>
    /// کاربر مالک
    /// </summary>
    public virtual User? User { get; set; }

    /// <summary>
    /// مقادیر این فیلد در معاملات
    /// </summary>
    public virtual ICollection<TradeCustomField> TradeCustomFields { get; set; } = new List<TradeCustomField>();
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Entities/FieldDefinition.cs
// =============================================================================