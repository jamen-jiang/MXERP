using Snow.Application.Dtos;

namespace MXERP.Application.RetailOrderWorkSteps.Queries;

/// <summary>
/// 散镜订单工作步骤响应: 与 Java 侧 RetailOrderWorkStepResponse 字段一致
/// </summary>
/// <remarks>
/// Java 的 createdOn 对应实体基类的 CreationTime; Java BaseResponse 的
/// createdBy/createdByName/updatedBy/updatedByName/updatedOn 对应
/// CreatorId/Creator/LastModifierId/LastModifier/LastModificationTime。
/// </remarks>
public sealed class RetailOrderWorkStepDto : AuditedEntityDto
{
    /// <summary>
    /// 序列
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// 组织机构Id
    /// </summary>
    public long DepartmentId { get; set; }

    /// <summary>
    /// 组织机构代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 组织机构名称
    /// </summary>
    public string DepartmentName { get; set; } = string.Empty;

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 上一个序列(可空)
    /// </summary>
    public int? PrevSequence { get; set; }

    /// <summary>
    /// 上一个步骤名称(可空)
    /// </summary>
    public string? PrevName { get; set; }

    /// <summary>
    /// 下一个序列(可空)
    /// </summary>
    public int? NextSequence { get; set; }

    /// <summary>
    /// 下一个步骤名称(可空)
    /// </summary>
    public string? NextName { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
