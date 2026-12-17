using Mapster;
using MXERP.Application.Employees.Queries;
using MXERP.Application.Summarys;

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
        config
            .ForType<EmployeeSummary, EmployeeDto>()
            .Map(dest => dest, src => src.Employee)
            .Map(
                dest => dest.DepartmentCode,
                src =>
                    src.DepartmentSummary == null
                        ? (string?)null
                        : src.DepartmentSummary.Department.Code
            )
            .Map(
                dest => dest.DepartmentName,
                src =>
                    src.DepartmentSummary == null
                        ? (string?)null
                        : src.DepartmentSummary.Department.Name
            );
    }
}
