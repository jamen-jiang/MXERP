using Mapster;
using MXERP.Application.Departments.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.Departments;

/// <summary>
/// 部门查询映射: 把「部门左连接公司、再左连接父部门」的中间形状摊平成 <see cref="DepartmentDto"/>
/// <para>公司缺失时 CompanyCode/CompanyName 为空串, 父部门缺失时 ParentCode/ParentName 为 null, 与 Java 侧 DepartmentQueryMapper.xml 一致。</para>
/// </summary>
public sealed class DepartmentMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<DepartmentJoinShape, DepartmentDto>()
            .Map(dest => dest.Id, src => src.Department.Id)
            .Map(dest => dest.CompanyId, src => src.Department.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.Level, src => src.Department.Level)
            .Map(dest => dest.ParentId, src => src.Department.ParentId)
            .Map(dest => dest.ParentCode, src => src.Parent == null ? (string?)null : src.Parent.Code)
            .Map(dest => dest.ParentName, src => src.Parent == null ? (string?)null : src.Parent.Name)
            .Map(dest => dest.Code, src => src.Department.Code)
            .Map(dest => dest.Name, src => src.Department.Name)
            .Map(dest => dest.NumberCode, src => src.Department.NumberCode)
            .Map(dest => dest.Telephone, src => src.Department.Telephone)
            .Map(dest => dest.Fax, src => src.Department.Fax)
            .Map(dest => dest.Email, src => src.Department.Email)
            .Map(dest => dest.Sort, src => src.Department.Sort)
            .Map(dest => dest.Address, src => src.Department.Address)
            .Map(dest => dest.Remark, src => src.Department.Remark)
            .Map(dest => dest.CreatorId, src => src.Department.CreatorId)
            .Map(dest => dest.Creator, src => src.Department.Creator)
            .Map(dest => dest.CreationTime, src => src.Department.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Department.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Department.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Department.LastModificationTime);

        config.ForType<DepartmentView, DepartmentDto>()
            .Map(dest => dest.Id, src => src.Department.Id)
            .Map(dest => dest.CompanyId, src => src.Department.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.Level, src => src.Department.Level)
            .Map(dest => dest.ParentId, src => src.Department.ParentId)
            .Map(dest => dest.ParentCode, src => src.ParentCode)
            .Map(dest => dest.ParentName, src => src.ParentName)
            .Map(dest => dest.Code, src => src.Department.Code)
            .Map(dest => dest.Name, src => src.Department.Name)
            .Map(dest => dest.NumberCode, src => src.Department.NumberCode)
            .Map(dest => dest.Telephone, src => src.Department.Telephone)
            .Map(dest => dest.Fax, src => src.Department.Fax)
            .Map(dest => dest.Email, src => src.Department.Email)
            .Map(dest => dest.Sort, src => src.Department.Sort)
            .Map(dest => dest.Address, src => src.Department.Address)
            .Map(dest => dest.Remark, src => src.Department.Remark)
            .Map(dest => dest.CreatorId, src => src.Department.CreatorId)
            .Map(dest => dest.Creator, src => src.Department.Creator)
            .Map(dest => dest.CreationTime, src => src.Department.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Department.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Department.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Department.LastModificationTime);
    }
}
