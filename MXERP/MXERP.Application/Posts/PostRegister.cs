using Mapster;
using MXERP.Application.Posts.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.Posts;

/// <summary>
/// 岗位查询映射: 把 PostSummary 摊平成 <see cref="PostDto"/>
/// <para>部门缺失时 DepartmentCode/DepartmentName 为空串, 公司缺失时 CompanyId 为 0、代码名称为空串, 职级缺失时 RankName 为空串。</para>
/// <para>角色列表由 PostSummary 内置的 Roles 直接投影。</para>
/// </summary>
public sealed class PostRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<PostSummary, PostDto>()
            .Map(dest => dest.Id, src => src.Post.Id)
            .Map(dest => dest.Name, src => src.Post.Name)
            .Map(dest => dest.CompanyId, src => src.DepartmentSummary == null ? 0L : src.DepartmentSummary.Department.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.DepartmentSummary == null || src.DepartmentSummary.Company == null ? string.Empty : src.DepartmentSummary.Company.Code)
            .Map(dest => dest.CompanyName, src => src.DepartmentSummary == null || src.DepartmentSummary.Company == null ? string.Empty : src.DepartmentSummary.Company.Name)
            .Map(dest => dest.DepartmentId, src => src.Post.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.DepartmentSummary == null ? string.Empty : src.DepartmentSummary.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.DepartmentSummary == null ? string.Empty : src.DepartmentSummary.Department.Name)
            .Map(dest => dest.RankId, src => src.Post.RankId)
            .Map(dest => dest.RankName, src => src.Rank == null ? string.Empty : src.Rank.Name)
            .Map(dest => dest.Remark, src => src.Post.Remark)
            .Map(dest => dest.CreatorId, src => src.Post.CreatorId)
            .Map(dest => dest.Creator, src => src.Post.Creator)
            .Map(dest => dest.CreationTime, src => src.Post.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Post.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Post.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Post.LastModificationTime)
            .Map(dest => dest.Roles, src => src.Roles);
    }
}