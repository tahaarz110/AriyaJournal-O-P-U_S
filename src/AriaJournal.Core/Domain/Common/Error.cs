// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Common/Error.cs
// شماره فایل: 2
// توضیح: کلاس Error - اصلاح و تکمیل شده
// =============================================================================

namespace AriaJournal.Core.Domain.Common;

/// <summary>
/// کلاس خطا برای مدیریت پیام‌های خطا
/// </summary>
public sealed class Error : IEquatable<Error>
{
    public string Code { get; }
    public string Message { get; }

    private Error(string code, string message)
    {
        Code = code ?? string.Empty;
        Message = message ?? string.Empty;
    }

    public static readonly Error None = new(string.Empty, string.Empty);

    // خطاهای عمومی
    public static Error NotFound(string entity) => 
        new("NotFound", $"{entity} یافت نشد");
    
    public static Error Validation(string message) => 
        new("Validation", message);
    
    public static Error Conflict(string message) => 
        new("Conflict", message);
    
    public static Error Unauthorized(string message = "دسترسی غیرمجاز") => 
        new("Unauthorized", message);
    
    public static Error Internal(string message = "خطای داخلی سیستم") => 
        new("Internal", message);

    public static Error Custom(string code, string message) =>
        new(code, message);

    // خطاهای احراز هویت
    public static readonly Error InvalidCredentials = 
        new("Auth.InvalidCredentials", "نام کاربری یا رمز عبور اشتباه است");
    
    public static readonly Error UserExists = 
        new("Auth.UserExists", "این نام کاربری قبلاً ثبت شده است");
    
    public static readonly Error UserLocked = 
        new("Auth.UserLocked", "حساب کاربری قفل شده است. لطفاً چند دقیقه صبر کنید");
    
    public static readonly Error WeakPassword = 
        new("Auth.WeakPassword", "رمز عبور باید حداقل ۶ کاراکتر باشد");
    
    public static readonly Error InvalidRecoveryKey = 
        new("Auth.InvalidRecoveryKey", "کلید بازیابی نامعتبر است");

    public static readonly Error UserNotFound =
        new("Auth.UserNotFound", "کاربر یافت نشد");

    public static readonly Error NotAuthenticated =
        new("Auth.NotAuthenticated", "ابتدا وارد حساب کاربری شوید");

    // خطاهای داده
    public static readonly Error SaveFailed = 
        new("Data.SaveFailed", "خطا در ذخیره‌سازی اطلاعات");
    
    public static readonly Error DeleteFailed = 
        new("Data.DeleteFailed", "خطا در حذف اطلاعات");
    
    public static readonly Error TransactionFailed = 
        new("Data.TransactionFailed", "خطا در تراکنش");

    public static readonly Error DuplicateEntry =
        new("Data.DuplicateEntry", "این مورد قبلاً ثبت شده است");

    // خطاهای فایل
    public static readonly Error FileNotFound = 
        new("File.NotFound", "فایل یافت نشد");
    
    public static readonly Error InvalidSchema = 
        new("Schema.Invalid", "ساختار فایل Schema نامعتبر است");
    
    public static readonly Error BackupFailed = 
        new("Backup.Failed", "خطا در ایجاد نسخه پشتیبان");
    
    public static readonly Error RestoreFailed = 
        new("Backup.RestoreFailed", "خطا در بازیابی نسخه پشتیبان");

    public static readonly Error InvalidFileFormat =
        new("File.InvalidFormat", "فرمت فایل نامعتبر است");

    // خطاهای پلاگین
    public static readonly Error PluginLoadFailed = 
        new("Plugin.LoadFailed", "خطا در بارگذاری پلاگین");
    
    public static readonly Error PluginNotFound = 
        new("Plugin.NotFound", "پلاگین یافت نشد");
    
    public static readonly Error PluginDependencyMissing = 
        new("Plugin.DependencyMissing", "وابستگی پلاگین یافت نشد");

    public static readonly Error PluginAlreadyLoaded =
        new("Plugin.AlreadyLoaded", "این پلاگین قبلاً بارگذاری شده است");

    // خطاهای حساب
    public static readonly Error AccountNotFound =
        new("Account.NotFound", "حساب معاملاتی یافت نشد");

    public static readonly Error NoDefaultAccount =
        new("Account.NoDefault", "حساب پیش‌فرض تنظیم نشده است");

    // خطاهای معامله
    public static readonly Error TradeNotFound =
        new("Trade.NotFound", "معامله یافت نشد");

    public static readonly Error InvalidTradeData =
        new("Trade.InvalidData", "اطلاعات معامله نامعتبر است");

    public override string ToString() => $"[{Code}] {Message}";

    public bool Equals(Error? other)
    {
        if (other is null) return false;
        return Code == other.Code;
    }

    public override bool Equals(object? obj) => obj is Error error && Equals(error);

    public override int GetHashCode() => Code.GetHashCode();

    public static bool operator ==(Error? left, Error? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(Error? left, Error? right) => !(left == right);
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Common/Error.cs
// =============================================================================