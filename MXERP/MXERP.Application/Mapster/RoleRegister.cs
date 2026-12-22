using Mapster;
using MXERP.Application.Roles.Queries;
using MXERP.Domain.Roles;

using MXERP.Application.Roles;

namespace MXERP.Application.Mapster;

/// <summary>
/// 角色查询映射: 聚合到 <see cref="RoleDto"/>
/// <para>Java 侧 RoleQueryMapper.xml 的 From 只有 <c>FROM Role r</c>, 没有关联, 成员名与聚合对齐。</para>
/// </summary>
public sealed class RoleRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Role, RoleDto>();
    }
}
