using System.Linq.Expressions;

namespace System.Linq;

/// <summary>
/// 条件查询扩展：condition 为 true 时才追加谓词。
/// 替代旧 Snow.Core 1.0.0 提供的 SnowQueryableExtensions.WhereIf（Snow 0.1.0 已删除）。
/// </summary>
public static class QueryableExtensions
{
    /// <summary>
    /// 条件成立时按谓词过滤，否则原样返回。
    /// </summary>
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> queryable, bool condition, Expression<Func<T, bool>> predicate)
    {
        return condition ? queryable.Where(predicate) : queryable;
    }

    /// <summary>
    /// 带索引的条件过滤。
    /// </summary>
    public static IQueryable<T> WhereIf<T>(this IQueryable<T> queryable, bool condition, Expression<Func<T, int, bool>> predicate)
    {
        return condition ? queryable.Where(predicate) : queryable;
    }

    /// <summary>
    /// 具体查询类型上的条件过滤（保持 TQueryable 静态类型）。
    /// </summary>
    public static TQueryable WhereIf<T, TQueryable>(this TQueryable queryable, bool condition, Expression<Func<T, bool>> predicate)
        where TQueryable : IQueryable<T>
    {
        return condition ? (TQueryable)queryable.Where(predicate) : queryable;
    }

    /// <summary>
    /// 内存序列的条件过滤。
    /// </summary>
    public static IEnumerable<T> WhereIf<T>(this IEnumerable<T> source, bool condition, Func<T, bool> predicate)
    {
        return condition ? source.Where(predicate) : source;
    }

    /// <summary>
    /// 带索引的内存序列条件过滤。
    /// </summary>
    public static IEnumerable<T> WhereIf<T>(this IEnumerable<T> source, bool condition, Func<T, int, bool> predicate)
    {
        return condition ? source.Where(predicate) : source;
    }
}
