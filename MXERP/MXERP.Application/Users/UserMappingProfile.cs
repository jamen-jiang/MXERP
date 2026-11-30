using Mapster;
using MXERP.Application.Users.Queries;
using MXERP.Domain.Users;
using Snow.ObjectMapping;

namespace MXERP.Application.Users;

/// <summary>
/// 用户查询映射: 用户实体 -> <see cref="UserDto"/>
/// <para>岗位与角色不在这一层: 查询服务取出主表后按 UserId 批量回填, 避免 JOIN 放大行数。</para>
/// </summary>
public sealed class UserMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<User, UserDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.UserName, src => src.UserName)
            .Map(dest => dest.Email, src => src.Email)
            .Map(dest => dest.Password, src => src.Password)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.CreatorId, src => src.CreatorId)
            .Map(dest => dest.Creator, src => src.Creator)
            .Map(dest => dest.CreationTime, src => src.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.LastModificationTime);
    }
}
