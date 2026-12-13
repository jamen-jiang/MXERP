using Mapster;
using MXERP.Application.Employees.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.Employees;

/// <summary>
/// 员工查询映射: 把「员工左连接部门」的视图摊平成 <see cref="EmployeeDto"/>
/// <para>部门缺失时 DepartmentCode/DepartmentName 为 null, 与 Java 侧 EmployeeQueryMapper.xml 的表现一致。</para>
/// </summary>
public sealed class EmployeeRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EmployeeSummary, EmployeeDto>()
            .Map(dest => dest.Id, src => src.Employee.Id)
            .Map(dest => dest.Number, src => src.Employee.Number)
            .Map(dest => dest.BarCode, src => src.Employee.BarCode)
            .Map(dest => dest.Name, src => src.Employee.Name)
            .Map(dest => dest.DepartmentId, src => src.Employee.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.DepartmentSummary == null ? (string?)null : src.DepartmentSummary.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.DepartmentSummary == null ? (string?)null : src.DepartmentSummary.Department.Name)
            .Map(dest => dest.Gender, src => src.Employee.Gender)
            .Map(dest => dest.IsEnable, src => src.Employee.IsEnable)
            .Map(dest => dest.Remark, src => src.Employee.Remark)
            .Map(dest => dest.CreatorId, src => src.Employee.CreatorId)
            .Map(dest => dest.Creator, src => src.Employee.Creator)
            .Map(dest => dest.CreationTime, src => src.Employee.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Employee.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Employee.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Employee.LastModificationTime);
    }
}
