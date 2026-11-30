using Mapster;
using MXERP.Application.Posts.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.Posts;

/// <summary>
/// 岗位查询映射: 把「岗位左连接部门、部门左连接公司、岗位左连接职级」的中间形状摊平成 <see cref="PostDto"/>
/// <para>部门缺失时 DepartmentCode/DepartmentName 为空串, 公司缺失时 CompanyId 为 0、代码名称为空串, 职级缺失时 RankName 为空串。</para>
/// <para>角色列表不在这一层: 查询服务分页取出主表后按 PostId 批量回填。</para>
/// </summary>
public sealed class PostMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<PostJoinShape, PostDto>()
            .Map(dest => dest.Id, src => src.Post.Id)
            .Map(dest => dest.Name, src => src.Post.Name)
            .Map(dest => dest.CompanyId, src => src.Department == null ? 0L : src.Department.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.DepartmentId, src => src.Post.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? string.Empty : src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.RankId, src => src.Post.RankId)
            .Map(dest => dest.RankName, src => src.Rank == null ? string.Empty : src.Rank.Name)
            .Map(dest => dest.Remark, src => src.Post.Remark)
            .Map(dest => dest.CreatorId, src => src.Post.CreatorId)
            .Map(dest => dest.Creator, src => src.Post.Creator)
            .Map(dest => dest.CreationTime, src => src.Post.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Post.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Post.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Post.LastModificationTime);
    }
}
