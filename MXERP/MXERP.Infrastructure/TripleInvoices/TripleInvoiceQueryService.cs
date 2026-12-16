using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.TripleInvoices.Queries;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.TripleInvoices;

/// <summary>
/// 三联发票查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 TripleInvoiceQueryServiceImpl + TripleInvoiceQueryMapper.getByRetailOrderId。
/// 直接查询 <see cref="MXERP.Application.Summarys.TripleInvoiceSummary"/>, 由映射摊平成 Dto。
/// </remarks>
[ScopedService]
public sealed class TripleInvoiceQueryService : ITripleInvoiceQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public TripleInvoiceQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<TripleInvoiceDto?> GetByRetailOrderIdAsync(long retailOrderId, CancellationToken cancellationToken = default)
    {
        return await _context.TripleInvoiceSummary
            .Where(x => x.TripleInvoice.RetailOrderId == retailOrderId)
            .ProjectToType<TripleInvoiceDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }
}
