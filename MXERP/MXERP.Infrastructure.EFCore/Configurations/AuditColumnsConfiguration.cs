using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Snow.Auditing;
using Snow.Domain.Entities;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// 公用列的显式口径: 主键、审计列、软删除列由 <c>SnowDbContext</c> 统一维护, 各实体的 Configurations 不重复声明,
/// 这里按实体实现的 Snow 接口把它们全部显式写出来, 不依赖 CLR 类型的隐式约定。
/// <para>名称列长度取 nvarchar(50); 库内非空的列不写 IsRequired(), 可空的列显式声明 IsRequired(false)。</para>
/// </summary>
internal static class AuditColumnsConfiguration
{
    /// <summary>
    /// 名称列长度
    /// </summary>
    private const int NameMaxLength = 50;

    /// <summary>
    /// 把公用列口径套到模型里的全部实体
    /// </summary>
    /// <param name="modelBuilder">模型构建器</param>
    public static void Apply(ModelBuilder modelBuilder)
    {
        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            // 拥有类型(值对象)不是独立表, 也没有主键与审计列
            if (entityType.IsOwned())
            {
                continue;
            }

            EntityTypeBuilder builder = modelBuilder.Entity(entityType.ClrType);

            if (typeof(IEntity).IsAssignableFrom(entityType.ClrType))
            {
                // 主键: 库内 Id 为 bigint 自增列, 显式声明主键与自增, 不依赖 CLR 的 Id 命名约定
                builder.HasKey(nameof(IEntity.Id));
                builder.Property(nameof(IEntity.Id)).ValueGeneratedOnAdd();
            }

            if (typeof(ICreationAudited).IsAssignableFrom(entityType.ClrType))
            {
                // 创建审计三列在库内非空(CreatedBy bigint / CreatedByName nvarchar / CreatedOn datetime2)
                builder.Property(nameof(ICreationAudited.CreatorId));
                builder.Property(nameof(ICreationAudited.Creator)).HasMaxLength(NameMaxLength);
                builder.Property(nameof(ICreationAudited.CreationTime));
                // 创建时间是主要的排序与范围条件, 索引按倒序声明(EF 默认索引名 IX_<表>_CreationTime)
                builder.HasIndex(nameof(ICreationAudited.CreationTime)).IsDescending();
            }

            if (typeof(IModificationAudited).IsAssignableFrom(entityType.ClrType))
            {
                // 更新审计三列在库内可空(UpdatedBy / UpdatedByName / UpdatedOn)
                builder.Property(nameof(IModificationAudited.LastModifierId)).IsRequired(false);
                builder.Property(nameof(IModificationAudited.LastModifier)).IsRequired(false).HasMaxLength(NameMaxLength);
                builder.Property(nameof(IModificationAudited.LastModificationTime)).IsRequired(false);
            }

            if (typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
            {
                // 软删除标记在库内非空(IsDeleted bit), 默认查询恒带 IsDeleted 过滤, 库内已有同名单列索引 IX_<表>_IsDeleted
                builder.Property(nameof(ISoftDelete.IsDeleted));
                builder.HasIndex(nameof(ISoftDelete.IsDeleted));
            }
        }
    }
}
