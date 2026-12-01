using MXERP.Application.Common.PackingSlips;
using MXERP.Application.PackingSlips.Commands;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.PackingSlips;

/// <summary>
/// 装箱单原始单数据源的缺省实现
/// </summary>
/// <remarks>
/// 当前 .NET 侧没有 JPDB(AS501) 与 MDDB65102 的客户端, 缺省实现一律返回 null,
/// 使 Add / AddFromColNumber / Import 走到与 Java 相同的 "原始单数据为空!" 分支, 行为可预期;
/// 接入真实网关时只需另写一个实现覆盖本类型即可(同一个接口只允许一个实现, 因此这里用 [SingletonService] 标记以便替换)。
/// </remarks>
[SingletonService]
public sealed class NullPackingSlipOrderSource : IPackingSlipOrderSource
{
    /// <inheritdoc />
    public Task<string?> GetCustomerOrderNumberByColNumberAsync(string colNumber, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<string?>(null);
    }

    /// <inheritdoc />
    public Task<PackingSlipPayload?> GetByOrderNumberAsync(string orderNumber, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<PackingSlipPayload?>(null);
    }
}
