// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Interfaces/IGenericRepository.cs
// شماره فایل: 20
// =============================================================================

using System.Linq.Expressions;

namespace AriaJournal.Core.Domain.Interfaces;

/// <summary>
/// اینترفیس Repository جنریک
/// </summary>
public interface IGenericRepository<T> where T : class
{
    /// <summary>
    /// دریافت بر اساس شناسه
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// دریافت همه
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// دریافت با شرط
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// دریافت اولین با شرط
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// بررسی وجود
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// شمارش
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    /// <summary>
    /// افزودن
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// افزودن چندتایی
    /// </summary>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// بروزرسانی
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// حذف
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// حذف چندتایی
    /// </summary>
    void DeleteRange(IEnumerable<T> entities);

    /// <summary>
    /// دریافت با Include
    /// </summary>
    Task<IEnumerable<T>> GetWithIncludeAsync(
        Expression<Func<T, bool>>? predicate = null,
        params Expression<Func<T, object>>[] includes);

    /// <summary>
    /// دریافت صفحه‌بندی شده
    /// </summary>
    Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Expression<Func<T, object>>? orderBy = null,
        bool descending = false);

    /// <summary>
    /// دسترسی به IQueryable برای کوئری‌های پیچیده
    /// </summary>
    IQueryable<T> Query();
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Interfaces/IGenericRepository.cs
// =============================================================================