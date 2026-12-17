using Mapster;
using MXERP.Application.Departments.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Departments;

/// <summary>
/// 部门查询映射: 把「部门左连接公司、再左连接父部门」的中间形状摊平成 <see cref="DepartmentDto"/>
/// <para>公司缺失时 CompanyCode/CompanyName 为空串, 父部门缺失时 ParentCode/ParentName 为 null, 与 Java 侧 DepartmentQueryMapper.xml 一致。</para>
/// </summary>
public sealed class DepartmentRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<DepartmentSummary, DepartmentDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.Department)
            .Map(
                dest => dest.CompanyCode,
                src => src.Company == null ? string.Empty : src.Company.Code
            )
            .Map(
                dest => dest.CompanyName,
                src => src.Company == null ? string.Empty : src.Company.Name
            )
            .Map(dest => dest.ParentId, src => src.Department.ParentId)
            .Map(dest => dest.ParentCode, src => src.ParentCode)
            .Map(dest => dest.ParentName, src => src.ParentName);
    }
}
