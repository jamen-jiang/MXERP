using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// 为 <see cref="MXERPReadOnlyDbContext"/> 的查询自动给 SQL 中的 FROM/JOIN 表追加 <c>WITH (NOLOCK)</c>。
/// </summary>
public sealed class MXERPNoLockInterceptor : DbCommandInterceptor
{
    private static readonly Regex TableAliasPattern = new(
        @"(?<table>(?:FROM|JOIN)\s+(?:\[[A-Za-z_]\w*\]\.)?\[[A-Za-z_]\w*\]\s+AS\s+\[[A-Za-z_]\w*\])(?!\s+WITH\s*\(\s*NOLOCK\s*\))",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <inheritdoc />
    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        ApplyNoLock(command, eventData);
        return base.ReaderExecuting(command, eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        ApplyNoLock(command, eventData);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    /// <inheritdoc />
    public override InterceptionResult<object> ScalarExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result)
    {
        ApplyNoLock(command, eventData);
        return base.ScalarExecuting(command, eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<object> result,
        CancellationToken cancellationToken = default)
    {
        ApplyNoLock(command, eventData);
        return base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }

    /// <inheritdoc />
    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyNoLock(command, eventData);
        return base.NonQueryExecuting(command, eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command,
        CommandEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyNoLock(command, eventData);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    private static void ApplyNoLock(DbCommand command, CommandEventData eventData)
    {
        if (eventData.Context is not MXERPReadOnlyDbContext)
        {
            return;
        }

        string sql = TableAliasPattern.Replace(command.CommandText, "${table} WITH (NOLOCK)");
        if (!string.Equals(sql, command.CommandText, StringComparison.Ordinal))
        {
            command.CommandText = sql;
        }
    }
}
