using Snow.Domain.Entities;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;

namespace MXERP.Domain.CustomerGroups;

/// <summary>
/// 客户分组聚合根
/// <para>创建走 CustomerGroupFactory, 修改走 Modify。</para>
/// </summary>
public class CustomerGroup : AuditedAggregateRoot
{
    /// <summary>
    /// 类型(可空)
    /// </summary>
    public string? Type { get; private set; }

    /// <summary>
    /// 客户分组代码(唯一, 未删除行内唯一)
    /// </summary>
    public string Code { get; private set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; private set; }

    /// <summary>
    /// 付款方式(可空)
    /// </summary>
    public string? PayMode { get; private set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; private set; }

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
    /// <param name="type">类型(可空, 必须是 CustomerGroupTypeEnum)</param>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="payMode">付款方式(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注</param>
    internal CustomerGroup(string? type, string code, string name, long currencyId, string? payMode, string? address, string? remark)
    {
        if (code.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组代码不能为空");
        }

        if (name.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组名称不能为空");
        }

        Type = type.IsNullOrWhiteSpace() ? null : type.ToEnumName<CustomerGroupTypeEnum>("类型");
        Code = code.Trim();
        Name = name.Trim();
        CurrencyId = currencyId;
        PayMode = payMode;
        Address = address;
        Remark = remark;
    }

    /// <summary>
    /// 修改客户分组
    /// </summary>
    /// <param name="type">类型(可空, 必须是 CustomerGroupTypeEnum)</param>
    /// <param name="code">客户分组代码</param>
    /// <param name="name">客户分组名称</param>
    /// <param name="currencyId">币种Id</param>
    /// <param name="payMode">付款方式(可空)</param>
    /// <param name="address">地址(可空)</param>
    /// <param name="remark">备注</param>
    internal void Modify(string? type, string code, string name, long currencyId, string? payMode, string? address, string? remark)
    {
        if (code.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组代码不能为空");
        }

        if (name.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("客户分组名称不能为空");
        }

        Type = type.IsNullOrWhiteSpace() ? null : type.ToEnumName<CustomerGroupTypeEnum>("类型");
        Code = code.Trim();
        Name = name.Trim();
        CurrencyId = currencyId;
        PayMode = payMode;
        Address = address;
        Remark = remark;
    }
}
