using Mapster;
using MXERP.Application.Posts.Queries;
using MXERP.Application.Summarys;

using MXERP.Application.Posts;

namespace MXERP.Application.Mapster;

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
        config
            .ForType<PostSummary, PostDto>()
            .Map(dto => dto, domain => domain.Post)
            .Map(dto => dto.DepartmentCode, domain => domain.DepartmentSummary.Department.Code)
            .Map(dto => dto.DepartmentName, domain => domain.DepartmentSummary.Department.Name)
            .Map(dto => dto.CompanyId, domain => domain.DepartmentSummary.Company.Id)
            .Map(dto => dto.CompanyCode, domain => domain.DepartmentSummary.Company.Code)
            .Map(dto => dto.CompanyName, domain => domain.DepartmentSummary.Company.Name)
            .Map(dto => dto.Roles, domain => domain.Roles)
            .Map(dto => dto.RankName, domain => domain.Rank.Name);
    }
}
