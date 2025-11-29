// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Schemas/SchemaDefinition.cs
// شماره فایل: 16
// =============================================================================

namespace AriaJournal.Core.Domain.Schemas;

/// <summary>
/// تعریف Schema کامل یک ماژول
/// </summary>
public class SchemaDefinition
{
    /// <summary>
    /// نام ماژول
    /// </summary>
    public string Module { get; set; } = string.Empty;

    /// <summary>
    /// نسخه Schema
    /// </summary>
    public string Version { get; set; } = "1.0";

    /// <summary>
    /// لیست فرم‌ها
    /// </summary>
    public List<FormSchema> Forms { get; set; } = new();
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Schemas/SchemaDefinition.cs
// =============================================================================