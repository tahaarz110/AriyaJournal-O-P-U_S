// =============================================================================
// فایل: src/AriaJournal.Core/Infrastructure/Data/AriaDbContext.cs
// شماره فایل: 38
// توضیح: DbContext اصلی - اصلاح و تکمیل شده
// =============================================================================

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AriaJournal.Core.Domain.Entities;

namespace AriaJournal.Core.Infrastructure.Data;

/// <summary>
/// DbContext اصلی برنامه
/// </summary>
public class AriaDbContext : DbContext
{
    private readonly string _connectionString;
    private static readonly string AppDataPath;
    private static readonly string DefaultDbPath;

    static AriaDbContext()
    {
        AppDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AriaJournal");
        
        Directory.CreateDirectory(AppDataPath);
        DefaultDbPath = Path.Combine(AppDataPath, "aria.db");
    }

    public AriaDbContext()
    {
        _connectionString = $"Data Source={DefaultDbPath}";
    }

    public AriaDbContext(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public AriaDbContext(DbContextOptions<AriaDbContext> options) : base(options)
    {
        _connectionString = Database.GetConnectionString() ?? $"Data Source={DefaultDbPath}";
    }

    // DbSet ها
    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Trade> Trades => Set<Trade>();
    public DbSet<FieldDefinition> FieldDefinitions => Set<FieldDefinition>();
    public DbSet<TradeCustomField> TradeCustomFields => Set<TradeCustomField>();
    public DbSet<Screenshot> Screenshots => Set<Screenshot>();
    public DbSet<Settings> Settings => Set<Settings>();
    public DbSet<RecycleBin> RecycleBin => Set<RecycleBin>();
    public DbSet<PluginState> PluginStates => Set<PluginState>();
    public DbSet<MigrationHistory> MigrationHistories => Set<MigrationHistory>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(_connectionString);
            
            #if DEBUG
            optionsBuilder.EnableSensitiveDataLogging();
            optionsBuilder.EnableDetailedErrors();
            #endif
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // اعمال تنظیمات از فایل‌های Configuration
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AriaDbContext).Assembly);
    }

    /// <summary>
    /// ذخیره با مدیریت تاریخ ایجاد و ویرایش
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;

        foreach (var entry in ChangeTracker.Entries())
        {
            // رد کردن MigrationHistory از این منطق
            if (entry.Entity is MigrationHistory)
                continue;

            // تنظیم تاریخ ایجاد
            if (entry.State == EntityState.Added)
            {
                var createdAtProperty = entry.Entity.GetType().GetProperty("CreatedAt");
                if (createdAtProperty != null && createdAtProperty.PropertyType == typeof(DateTime))
                {
                    var currentValue = (DateTime)createdAtProperty.GetValue(entry.Entity)!;
                    if (currentValue == default)
                    {
                        createdAtProperty.SetValue(entry.Entity, now);
                    }
                }
            }

            // تنظیم تاریخ ویرایش
            if (entry.State == EntityState.Modified)
            {
                var updatedAtProperty = entry.Entity.GetType().GetProperty("UpdatedAt");
                if (updatedAtProperty != null && updatedAtProperty.PropertyType == typeof(DateTime?))
                {
                    updatedAtProperty.SetValue(entry.Entity, now);
                }
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// ذخیره همزمان با مدیریت تاریخ‌ها
    /// </summary>
    public override int SaveChanges()
    {
        return SaveChangesAsync().GetAwaiter().GetResult();
    }

    /// <summary>
    /// دریافت مسیر دیتابیس
    /// </summary>
    public string GetDatabasePath()
    {
        if (_connectionString.StartsWith("Data Source="))
        {
            return _connectionString.Substring("Data Source=".Length);
        }
        return _connectionString;
    }

    /// <summary>
    /// دریافت مسیر پوشه برنامه
    /// </summary>
    public static string GetAppDataPath() => AppDataPath;

    /// <summary>
    /// بررسی وجود دیتابیس
    /// </summary>
    public bool DatabaseExists()
    {
        return File.Exists(GetDatabasePath());
    }

    /// <summary>
    /// ایجاد دیتابیس در صورت عدم وجود
    /// </summary>
    public async Task EnsureCreatedAsync()
    {
        await Database.EnsureCreatedAsync();
    }
}

// =============================================================================
// پایان فایل
// =============================================================================