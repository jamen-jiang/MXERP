using Mapster;
using MXERP.Application.Users.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Users;
using Snow.ObjectMapping;

namespace MXERP.Application.Users;

/// <summary>
/// 用户查询映射: UserSummary 到 <see cref="UserDto"/>
/// <para>岗位与角色由 UserSummary 的集合投影直接映射。</para>
/// </summary>
public sealed class UserRegister : IRegister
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

        config.ForType<UserSummary, UserDto>()
            .Map(dest => dest.Id, src => src.User.Id)
            .Map(dest => dest.Name, src => src.User.Name)
            .Map(dest => dest.UserName, src => src.User.UserName)
            .Map(dest => dest.Email, src => src.User.Email)
            .Map(dest => dest.Password, src => src.User.Password)
            .Map(dest => dest.Remark, src => src.User.Remark)
            .Map(dest => dest.CreatorId, src => src.User.CreatorId)
            .Map(dest => dest.Creator, src => src.User.Creator)
            .Map(dest => dest.CreationTime, src => src.User.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.User.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.User.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.User.LastModificationTime)
            .Map(dest => dest.Roles, src => src.Roles)
            .Map(dest => dest.Posts, src => src.PostViews);
    }
}
