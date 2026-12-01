using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Enums;
using Snow.Messaging;

namespace MXERP.Application.Common.Queries;

/// <summary>
/// 获取枚举下拉框列表: 对应 Java 侧 EnumController 的 GET /Enum/GetComboBoxs
/// </summary>
public sealed class GetComboBoxsQuery : IQuery<List<ComboBoxDto>>
{
}

/// <summary>
/// 获取枚举下拉框列表处理器
/// </summary>
public sealed class GetComboBoxsQueryHandler : IQueryHandler<GetComboBoxsQuery, List<ComboBoxDto>>
{
    private readonly EnumComboBoxProvider _enumComboBoxProvider;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="enumComboBoxProvider">枚举下拉框提供者</param>
    public GetComboBoxsQueryHandler(EnumComboBoxProvider enumComboBoxProvider)
    {
        _enumComboBoxProvider = enumComboBoxProvider;
    }

    /// <summary>
    /// 处理获取枚举下拉框列表
    /// </summary>
    /// <param name="query">查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>下拉框列表</returns>
    public Task<List<ComboBoxDto>> HandleAsync(GetComboBoxsQuery query, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_enumComboBoxProvider.GetComboBoxs());
    }
}
