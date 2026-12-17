using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PurchaseOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.Positions;
using MXERP.Domain.PurchaseOrders;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.PurchaseOrders;

/// <summary>
/// 采购单查询服务，统一从 <see cref="PurchaseOrderSummary" /> 投影响应。
/// </summary>
/// <remarks>
/// 流水号筛选需要在同公司、同产品类型、同月的单号集合中计算序号位置，因此保留内存匹配。
/// </remarks>
[ScopedService]
public sealed class PurchaseOrderQueryService : IPurchaseOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(fork =>
    {
        fork.ForType<PurchaseOrderSummary, PurchaseOrderDto>()
            .Ignore(dest => dest.SkuInfos)
            .Ignore(dest => dest.AuditLogs);
    });

    /// <summary>
    /// 构造器
    /// </summary>
    public PurchaseOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PurchaseOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.PurchaseOrderSummary
            .Where(x => x.PurchaseOrder.Id == id)
            .ProjectToType<PurchaseOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        return await _context.PurchaseOrderSummary
            .Where(x => idList.Contains(x.PurchaseOrder.Id))
            .OrderByDescending(x => x.PurchaseOrder.CreationTime)
            .ProjectToType<PurchaseOrderDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseOrderItemDto>> GetItemListAsync(long purchaseOrderId, CancellationToken cancellationToken = default)
    {
        return await _context.PurchaseOrderItemSummary
            .Where(x => x.PurchaseOrderItem.PurchaseOrderId == purchaseOrderId)
            .OrderBy(x => x.PurchaseOrderItem.Id)
            .ProjectToType<PurchaseOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseOrderDto>> GetPageAsync(GetPagePurchaseOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseOrderSummary> queryable = _context.PurchaseOrderSummary;

        queryable = queryable.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.PurchaseOrder.ProductType == query.ProductType);
        queryable = queryable.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.PurchaseOrder.Number.Contains(query.Number!));
        queryable = queryable.WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.PurchaseOrder.RelationType == query.RelationType);
        queryable = queryable.WhereIf(!query.RelationNumber.IsNullOrWhiteSpace(),
            x => x.PurchaseOrder.PurchaseOrderItems.Any(item => item.PurchaseOrderRelations.Any(relation => relation.RelationNumber == query.RelationNumber)));
        queryable = queryable.WhereIf(query.CompanyId is > 0, x => x.PurchaseOrder.CompanyId == query.CompanyId!.Value);
        queryable = queryable.WhereIf(query.SupplierId is > 0, x => x.PurchaseOrder.SupplierId == query.SupplierId!.Value);
        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.PurchaseOrder.PurchaseOrderItems.Any(item => item.SpuId == query.SpuId!.Value));
        queryable = queryable.WhereIf(query.WarehouseId is > 0, x => x.PurchaseOrder.PurchaseOrderItems.Any(item => item.WarehouseId == query.WarehouseId!.Value));
        queryable = queryable.WhereIf(!query.Creator.IsNullOrWhiteSpace(), x => x.PurchaseOrder.Creator.Contains(query.Creator!));
        queryable = queryable.WhereIf(query.CreationTimeStart is not null, x => x.PurchaseOrder.CreationTime >= query.CreationTimeStart!.Value);
        queryable = queryable.WhereIf(query.CreationTimeEnd is not null, x => x.PurchaseOrder.CreationTime <= query.CreationTimeEnd!.Value);
        queryable = queryable.WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.PurchaseOrder.Status == query.Status);

        if (!query.SerialNumber.IsNullOrWhiteSpace())
        {
            queryable = await ApplySerialNumberFilterAsync(queryable, query.SerialNumber!, cancellationToken);
        }

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<PurchaseOrderDto> list = await queryable
            .OrderByDescending(x => x.PurchaseOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<PurchaseOrderDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PurchaseOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 按流水号中的公司、年月、仓位代码和序号筛选采购单。
    /// </summary>
    private async Task<IQueryable<PurchaseOrderSummary>> ApplySerialNumberFilterAsync(
        IQueryable<PurchaseOrderSummary> queryable,
        string serialNumber,
        CancellationToken cancellationToken)
    {
        SerialNumberParts parts = ParseSerialNumber(serialNumber);
        List<long> companyIds = await _context.Company
            .Where(x => (x.NumberCode ?? string.Empty) == parts.CompanyNumberCode)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (companyIds.Count == 0)
        {
            return queryable.Where(x => false);
        }

        queryable = queryable
            .Where(x => companyIds.Contains(x.PurchaseOrder.CompanyId))
            .Where(x => x.PurchaseOrder.CreationTime.Year == parts.Year
                && x.PurchaseOrder.CreationTime.Month == parts.Month);

        if (!string.IsNullOrEmpty(parts.PositionCode))
        {
            string positionCode = parts.PositionCode;
            queryable = queryable.Where(x => _context.Position.Any(p => p.Id == x.PurchaseOrder.PositionId
                && ((x.PurchaseOrder.ProductType == nameof(ProductTypeEnum.EndProduct) && p.EndProductCode == positionCode)
                    || (x.PurchaseOrder.ProductType == nameof(ProductTypeEnum.SemiProduct) && p.SemiProductCode == positionCode))));
        }

        List<PurchaseOrderSequenceRow> rows = await queryable
            .Where(x => x.PurchaseOrder.Status != nameof(PurchaseOrderStatusEnum.Canceled))
            .Select(x => new PurchaseOrderSequenceRow
            {
                Id = x.PurchaseOrder.Id,
                CompanyId = x.PurchaseOrder.CompanyId,
                ProductType = x.PurchaseOrder.ProductType,
                Number = x.PurchaseOrder.Number,
            })
            .ToListAsync(cancellationToken);

        Dictionary<(long, string), List<PurchaseOrderSequenceRow>> groups = rows
            .GroupBy(x => (x.CompanyId, x.ProductType))
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Number, StringComparer.Ordinal).ToList());

        List<long> matchedIds = [];
        foreach (PurchaseOrderSequenceRow row in rows)
        {
            List<PurchaseOrderSequenceRow> group = groups[(row.CompanyId, row.ProductType)];
            int sequence = group.FindIndex(x => x.Id == row.Id) + 1;
            if (sequence == parts.Sequence)
            {
                matchedIds.Add(row.Id);
            }
        }

        return queryable.Where(x => matchedIds.Contains(x.PurchaseOrder.Id));
    }

    /// <summary>
    /// 解析流水号：公司数字编码 + 可选仓位代码 + 年月序号。
    /// </summary>
    private static SerialNumberParts ParseSerialNumber(string serialNumber)
    {
        try
        {
            string[] parts = serialNumber.Split('-');
            string companyNumberCode;
            string? positionCode = null;
            string number;

            if (parts.Length == 3)
            {
                companyNumberCode = parts[0];
                positionCode = parts[1];
                number = parts[2];
            }
            else if (parts.Length == 2)
            {
                companyNumberCode = parts[0];
                number = parts[1];
            }
            else
            {
                throw new UserFriendlyException("请输入正确的流水号,不支持模糊筛选!");
            }

            string yearMonth = "20" + number.Substring(0, 4);
            return new SerialNumberParts
            {
                CompanyNumberCode = companyNumberCode,
                PositionCode = positionCode,
                Year = int.Parse(yearMonth.Substring(0, 4)),
                Month = int.Parse(yearMonth.Substring(4)),
                Sequence = int.Parse(number.Substring(4)),
            };
        }
        catch (BusinessException)
        {
            throw;
        }
        catch (Exception)
        {
            throw new UserFriendlyException("请输入正确的流水号,不支持模糊筛选!");
        }
    }

    private sealed class SerialNumberParts
    {
        /// <summary>
        /// 公司编号代码
        /// </summary>
        public string CompanyNumberCode { get; set; } = string.Empty;
        /// <summary>
        /// 职位代码
        /// </summary>
        public string? PositionCode { get; set; }
        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }
        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }
        /// <summary>
        /// 流水号
        /// </summary>
        public int Sequence { get; set; }
    }

    private sealed class PurchaseOrderSequenceRow
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 公司Id
        /// </summary>
        public long CompanyId { get; set; }
        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; } = string.Empty;
        /// <summary>
        /// 采购单号
        /// </summary>
        public string Number { get; set; } = string.Empty;
    }
}
