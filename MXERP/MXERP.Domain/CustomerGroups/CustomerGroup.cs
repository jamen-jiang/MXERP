using Snow.Domain.Entities;
using Snow.Exceptions;

namespace MXERP.Domain.CustomerGroups;

/// <summary>
/// 客户分组聚合根
/// <para>创建走 CustomerGroupFactory, 修改走 Modify。</para>
/// </summary>
public class CustomerGroup : AuditedAggregateRoot
{
    /// <summary>
    /// 客户分组代码(唯一, 未删除行内唯一)
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; private set; }

    /// <summary>
    /// EF Core 物化用
    /// </summary>
    private CustomerGroup()
    {
    }

    /// <summary>
    /// 创建客户分组(仅供 CustomerGroupFactory 调用)
    /// </summary>
    internal CustomerGroup(string code, string name, string? remark)
    {
        if (code.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组代码不能为空");
        }

        if (name.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组名称不能为空");
        }

        Code = code.Trim();
        Name = name.Trim();
        Remark = remark;
    }

    /// <summary>
    /// 修改客户分组代码、名称与备注
    /// </summary>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="remark">备注</param>
    public void Modify(string code, string name, string? remark)
    {
        if (code.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组代码不能为空");
        }

        if (name.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组名称不能为空");
        }

        Code = code.Trim();
        Name = name.Trim();
        Remark = remark;
    }
}
