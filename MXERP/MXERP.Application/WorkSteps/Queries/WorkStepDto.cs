using Snow.Application.Dtos;

namespace MXERP.Application.WorkSteps.Queries;

/// <summary>
/// 工作步骤响应: 与 Java 侧 WorkStepResponse 字段一致
/// </summary>
/// <remarks>
/// Java 的 createdOn 对应实体基类的 CreationTime; Java BaseResponse 的
/// createdBy/createdByName/updatedBy/updatedByName/updatedOn 对应
/// CreatorId/Creator/LastModifierId/LastModifier/LastModificationTime。
/// </remarks>
public sealed class WorkStepDto : AuditedEntityDto
{
    /// <summary>
    /// 序列
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// 所属部门Id
    /// </summary>
    public long DepartmentId { get; set; }

    /// <summary>
    /// 所属部门代码
    /// </summary>
    public string DepartmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 所属部门名称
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
    /// 是否必须
    /// </summary>
    public bool IsMust { get; set; }

    /// <summary>
    /// 上一个序列(可空)
    /// </summary>
    public int? PrevSequence { get; set; }

    /// <summary>
    /// 上一个工作步骤名称(可空)
    /// </summary>
    public string? PrevName { get; set; }

    /// <summary>
    /// 下一个序列(可空)
    /// </summary>
    public int? NextSequence { get; set; }

    /// <summary>
    /// 下一个工作步骤名称(可空)
    /// </summary>
    public string? NextName { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
