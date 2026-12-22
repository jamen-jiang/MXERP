using Mapster;
using MXERP.Application.RetailOrderWorkSteps;
using MXERP.Application.RetailOrderWorkSteps.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 散镜订单工作步骤查询映射: 把「工作步骤左连接部门 + 自连接上一个/下一个步骤」的视图摊平成 <see cref="RetailOrderWorkStepDto"/>
/// <para>部门缺失时部门代码/名称为空串(与 Java 侧 Mapper 的 IFNULL 语义一致); 上一个/下一个步骤缺失时为 null。</para>
/// </summary>
public sealed class RetailOrderWorkStepRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<RetailOrderWorkStepSummary, RetailOrderWorkStepDto>()
            .Map(dest => dest, src => src.WorkStep)
            .Map(dest => dest.DepartmentCode, src => src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department.Name)
            .Map(dest => dest.PrevSequence, src => src.PrevWorkStep.Sequence)
            .Map(dest => dest.PrevName, src => src.PrevWorkStep.Name)
            .Map(dest => dest.NextSequence, src => src.NextWorkStep.Sequence)
            .Map(dest => dest.NextName, src => src.NextWorkStep.Name);
    }
}
