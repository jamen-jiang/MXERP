using Mapster;
using MXERP.Application.Summarys;
using MXERP.Application.Users.Queries;
using MXERP.Domain.Users;

using MXERP.Application.Users;

namespace MXERP.Application.Mapster;

/// <summary>
/// 用户查询映射: UserSummary 到 <see cref="UserDto"/>
/// <para>岗位与角色由 UserSummary 的集合投影直接映射。</para>
/// </summary>
public sealed class UserRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<UserSummary, UserDto>()
            .Map(dest => dest, src => src.User)
            .Map(dest => dest.Roles, src => src.Roles)
            .Map(dest => dest.Posts, src => src.PostSummarys);
    }
}
