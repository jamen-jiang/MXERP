using Mapster;
using MXERP.Application.Roles.Queries;
using MXERP.Domain.Roles;
using Snow.ObjectMapping;

namespace MXERP.Application.Roles;

/// <summary>
/// 角色查询映射: 聚合到 <see cref="RoleDto"/>
/// <para>Java 侧 RoleQueryMapper.xml 的 From 只有 <c>FROM Role r</c>, 没有关联, 成员名与聚合对齐。</para>
/// </summary>
public sealed class RoleMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<Role, RoleDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.CreatorId, src => src.CreatorId)
            .Map(dest => dest.Creator, src => src.Creator)
            .Map(dest => dest.CreationTime, src => src.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.LastModificationTime);
    }
}
