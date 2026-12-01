using Mapster;
using MXERP.Application.RetailOrderWorkSteps.Queries;
using Snow.ObjectMapping;

namespace MXERP.Application.RetailOrderWorkSteps;

/// <summary>
/// 散镜订单工作步骤查询映射: 把「工作步骤左连接部门 + 自连接上一个/下一个步骤」的中间形状摊平成 <see cref="RetailOrderWorkStepDto"/>
/// <para>部门缺失时部门代码/名称为空串(与 Java 侧 Mapper 的 IFNULL 语义一致); 上一个/下一个步骤缺失时为 null。</para>
/// </summary>
public sealed class RetailOrderWorkStepMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<RetailOrderWorkStepJoinShape, RetailOrderWorkStepDto>()
            .Map(dest => dest.Id, src => src.RetailOrderWorkStep.Id)
            .Map(dest => dest.Sequence, src => src.RetailOrderWorkStep.Sequence)
            .Map(dest => dest.DepartmentId, src => src.RetailOrderWorkStep.DepartmentId)
            .Map(dest => dest.DepartmentCode, src => src.Department == null ? string.Empty : src.Department.Code)
            .Map(dest => dest.DepartmentName, src => src.Department == null ? string.Empty : src.Department.Name)
            .Map(dest => dest.Code, src => src.RetailOrderWorkStep.Code)
            .Map(dest => dest.Name, src => src.RetailOrderWorkStep.Name)
            .Map(dest => dest.PrevSequence, src => src.PrevWorkStep == null ? (int?)null : src.PrevWorkStep.Sequence)
            .Map(dest => dest.PrevName, src => src.PrevWorkStep == null ? null : src.PrevWorkStep.Name)
            .Map(dest => dest.NextSequence, src => src.NextWorkStep == null ? (int?)null : src.NextWorkStep.Sequence)
            .Map(dest => dest.NextName, src => src.NextWorkStep == null ? null : src.NextWorkStep.Name)
            .Map(dest => dest.Remark, src => src.RetailOrderWorkStep.Remark)
            .Map(dest => dest.CreatorId, src => src.RetailOrderWorkStep.CreatorId)
            .Map(dest => dest.Creator, src => src.RetailOrderWorkStep.Creator)
            .Map(dest => dest.CreationTime, src => src.RetailOrderWorkStep.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.RetailOrderWorkStep.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.RetailOrderWorkStep.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.RetailOrderWorkStep.LastModificationTime);
    }
}
