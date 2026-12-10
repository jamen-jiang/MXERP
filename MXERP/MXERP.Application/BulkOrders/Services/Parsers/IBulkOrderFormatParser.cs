using MXERP.Application.BulkOrders.Commands;
using MXERP.Domain.Common.Enums;
using Snow.Excel;

namespace MXERP.Application.BulkOrders.Services.Parsers;

/// <summary>
/// 批量订单 Excel 格式解析器。
/// <para>一个实现负责一种表头特征: 先由 <see cref="CanParse"/> 判断能否处理, 再由 <see cref="ParseAsync"/> 产出订单命令。</para>
/// <para>实现类用 <c>[ScopedService]</c> 由 Snow 约定注册到本接口, 因此同一接口可以有多个实现。</para>
/// <para>消费方必须按 <c>IEnumerable&lt;IBulkOrderFormatParser&gt;</c> 注入: 按单数注入只会拿到最后一个注册的实现。
/// 约定注册按实现类型全名字母序注册, 所以 <c>IEnumerable</c> 的枚举顺序即格式判定优先级。</para>
/// </summary>
public interface IBulkOrderFormatParser
{
    /// <summary>
    /// 负责的产品类型
    /// </summary>
    ProductTypeEnum ProductType { get; }

    /// <summary>
    /// 按表头特征判断能否解析
    /// </summary>
    /// <param name="firstSheet">第一个可见工作表快照</param>
    /// <returns>能解析返回 true</returns>
    bool CanParse(ExcelSheet firstSheet);

    /// <summary>
    /// 解析工作表快照为订单命令
    /// </summary>
    /// <param name="sheets">所有可见工作表快照</param>
    /// <param name="filename">原始文件名(用于错误信息)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单命令列表</returns>
    Task<List<AddBulkOrderCommand>> ParseAsync(List<ExcelSheet> sheets, string filename, CancellationToken cancellationToken = default);
}
