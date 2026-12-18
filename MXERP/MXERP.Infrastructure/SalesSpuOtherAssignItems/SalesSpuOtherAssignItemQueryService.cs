using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesSpuOtherAssignItems.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.SalesSpuOtherAssignItems;

/// <summary>
/// 销售产品其他分配项查询服务实现
/// </summary>
[ScopedService]
public sealed class SalesSpuOtherAssignItemQueryService : ISalesSpuOtherAssignItemQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public SalesSpuOtherAssignItemQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SalesSpuOtherAssignItemDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.SalesSpuOtherAssignItemSummary
            .Where(x => x.SalesSpuOtherAssignItem.Id == id)
            .ProjectToType<SalesSpuOtherAssignItemDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SalesSpuOtherAssignItemDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SalesSpuOtherAssignItemSummary
            .OrderByDescending(x => x.SalesSpuOtherAssignItem.CreationTime)
            .ThenByDescending(x => x.SalesSpuOtherAssignItem.Id)
            .ProjectToType<SalesSpuOtherAssignItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSpuOtherAssignItemDto>> GetPageAsync(GetPageSalesSpuOtherAssignItemsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SalesSpuOtherAssignItemSummary> queryable = _context.SalesSpuOtherAssignItemSummary
            .Where(x => x.SalesSpu != null && x.SalesSpu.ProductType == nameof(ProductTypeEnum.EndProduct));

        queryable = queryable.WhereIf(query.CustomerGroupId.HasValue && query.CustomerGroupId.Value > 0, x => x.SalesSpu != null && x.SalesSpu.CustomerGroupId == query.CustomerGroupId.GetValueOrDefault());

        queryable = queryable.WhereIf(!query.SalesSpuCode.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code.Contains(query.SalesSpuCode!));

        queryable = queryable.WhereIf(!query.Coating.IsNullOrWhiteSpace(), x => x.SalesSpuOtherAssignItem.Coating == query.Coating!);

        queryable = queryable.WhereIf(query.SpuId.HasValue && query.SpuId.Value > 0, x => x.SalesSpuOtherAssignItem.SpuId == query.SpuId.GetValueOrDefault());

        queryable = queryable.WhereIf(query.WarehouseId.HasValue && query.WarehouseId.Value > 0, x => x.SalesSpuOtherAssignItem.WarehouseId == query.WarehouseId.GetValueOrDefault());

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<SalesSpuOtherAssignItemDto> items = await queryable
            .OrderByDescending(x => x.SalesSpuOtherAssignItem.CreationTime)
            .ThenByDescending(x => x.SalesSpuOtherAssignItem.Id)
            .PageBy(query)
            .ProjectToType<SalesSpuOtherAssignItemDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SalesSpuOtherAssignItemDto>(totalCount, items);
    }
}
