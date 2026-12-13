using Mapster;
using MXERP.Application.RetailOrderWorkSteps.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.RetailOrderWorkSteps;

/// <summary>
/// 散镜订单工作步骤查询映射: 把「工作步骤左连接部门 + 自连接上一个/下一个步骤」的视图摊平成 <see cref="RetailOrderWorkStepDto"/>
/// <para>部门缺失时部门代码/名称为空串(与 Java 侧 Mapper 的 IFNULL 语义一致); 上一个/下一个步骤缺失时为 null。</para>
/// </summary>
public sealed class RetailOrderWorkStepRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<RetailOrderWorkStepSummary, RetailOrderWorkStepDto>()
            .Map(dest => dest.Id, src => src.WorkStep.Id)
            .Map(dest => dest.Sequence, src => src.WorkStep.Sequence)
            .Map(dest => dest.DepartmentId, src => src.WorkStep.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.DepartmentSummary == null ? string.Empty : src.DepartmentSummary.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.DepartmentSummary == null ? string.Empty : src.DepartmentSummary.Department.Name)
            .Map(dest => dest.Code, src => src.WorkStep.Code)
            .Map(dest => dest.Name, src => src.WorkStep.Name)
            .Map(dest => dest.PrevSequence, src => src.PrevWorkStep == null ? (int?)null : src.PrevWorkStep.Sequence)
            .Map(dest => dest.PrevName, src => src.PrevWorkStep == null ? null : src.PrevWorkStep.Name)
            .Map(dest => dest.NextSequence, src => src.NextWorkStep == null ? (int?)null : src.NextWorkStep.Sequence)
            .Map(dest => dest.NextName, src => src.NextWorkStep == null ? null : src.NextWorkStep.Name)
            .Map(dest => dest.Remark, src => src.WorkStep.Remark)
            .Map(dest => dest.CreatorId, src => src.WorkStep.CreatorId)
            .Map(dest => dest.Creator, src => src.WorkStep.Creator)
            .Map(dest => dest.CreationTime, src => src.WorkStep.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.WorkStep.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.WorkStep.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.WorkStep.LastModificationTime);
    }
}
