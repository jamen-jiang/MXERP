using Microsoft.EntityFrameworkCore;

namespace MXERP.Infrastructure.EFCore;

/// <summary>
/// 只读 DbContext: 复用 <see cref="MXERPDbContext"/> 的模型与连接配置, 但禁止保存更改;
/// 所有查询由 <see cref="MXERPNoLockInterceptor"/> 自动追加 NOLOCK。
/// </summary>
public sealed partial class MXERPReadOnlyDbContext : MXERPDbContext
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="options">EF Core 选项</param>
    public MXERPReadOnlyDbContext(DbContextOptions<MXERPReadOnlyDbContext> options)
        : base(options)
    {
    }

    /// <inheritdoc />
    public override int SaveChanges()
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    /// <inheritdoc />
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }

    /// <inheritdoc />
    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        throw new InvalidOperationException("只读上下文不允许保存更改。");
    }
}
