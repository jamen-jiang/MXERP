using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Skus.Queries;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Skus;
using MXERP.Common.Exceptions;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Skus;

/// <summary>
/// Sku 区间查询服务实现: 对应 Java 侧 BasicQueryServiceImpl 的 getListBySpuIds / getListBySalesSpuIds
/// </summary>
/// <remarks>
/// Java 侧 SQL 是 Sku LEFT JOIN Spu(或 SalesSku LEFT JOIN SalesSpu) 后把度数属性原样带出,
/// 没有 ORDER BY; 这里用同样的 LEFT JOIN 形态, 也不加排序。
/// </remarks>
[ScopedService]
public sealed class SkuQueryService : ISkuQueryService
{
    private readonly IReadOnlyRepository<Sku> _skuRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<SalesSku> _salesSkuRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuRepository">Sku 只读仓储</param>
    /// <param name="spuRepository">产品只读仓储</param>
    /// <param name="salesSkuRepository">销售Sku只读仓储</param>
    /// <param name="salesSpuRepository">销售产品只读仓储</param>
    public SkuQueryService(
        IReadOnlyRepository<Sku> skuRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<SalesSku> salesSkuRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository)
    {
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
        _salesSkuRepository = salesSkuRepository;
        _salesSpuRepository = salesSpuRepository;
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySpuIdsAsync(long spuId, CancellationToken cancellationToken = default)
    {
        IQueryable<Sku> skus = await _skuRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();

        // 与 Java 一致: LEFT JOIN, 产品缺失时只留 Sku 侧字段
        return await (from sku in skus
                      join spu in spus on sku.SpuId equals spu.Id into spuGroup
                      from spu in spuGroup.DefaultIfEmpty()
                      where sku.SpuId == spuId
                      select new SkuRangeDto
                      {
                          SkuId = sku.Id,
                          SpuId = sku.SpuId,
                          SpuCode = spu == null ? null : spu.Code,
                          SpuName = spu == null ? null : spu.Name,
                          KeyAttributes = sku.KeyAttributes,
                          OtherAttributes = sku.OtherAttributes,
                          SpuAttributes = spu == null ? null : spu.Attributes,
                      }).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySalesSpuIdsAsync(long salesSpuId, CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSku> salesSkus = await _salesSkuRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpus = await _salesSpuRepository.GetQueryableAsync();

        return await (from salesSku in salesSkus
                      join salesSpu in salesSpus on salesSku.SalesSpuId equals salesSpu.Id into salesSpuGroup
                      from salesSpu in salesSpuGroup.DefaultIfEmpty()
                      where salesSku.SalesSpuId == salesSpuId
                      select new SkuRangeDto
                      {
                          SalesSkuId = salesSku.Id,
                          SalesSpuId = salesSku.SalesSpuId,
                          SalesSpuCode = salesSpu == null ? null : salesSpu.Code,
                          SalesSpuName = salesSpu == null ? null : salesSpu.Name,
                          KeyAttributes = salesSku.KeyAttributes,
                          OtherAttributes = salesSku.OtherAttributes,
                          SpuAttributes = salesSpu == null ? null : salesSpu.Attributes,
                      }).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySpuIdListAsync(IReadOnlyCollection<long> spuIds, CancellationToken cancellationToken = default)
    {
        if (spuIds.Count == 0)
        {
            return [];
        }

        IQueryable<Sku> skus = await _skuRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();

        return await (from sku in skus
                      join spu in spus on sku.SpuId equals spu.Id into spuGroup
                      from spu in spuGroup.DefaultIfEmpty()
                      where spuIds.Contains(sku.SpuId)
                      select new SkuRangeDto
                      {
                          SkuId = sku.Id,
                          SpuId = sku.SpuId,
                          SpuCode = spu == null ? null : spu.Code,
                          SpuName = spu == null ? null : spu.Name,
                          KeyAttributes = sku.KeyAttributes,
                          OtherAttributes = sku.OtherAttributes,
                          SpuAttributes = spu == null ? null : spu.Attributes,
                      }).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuRangeDto>> GetListBySalesSpuIdListAsync(IReadOnlyCollection<long> salesSpuIds, CancellationToken cancellationToken = default)
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        IQueryable<SalesSku> salesSkus = await _salesSkuRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpus = await _salesSpuRepository.GetQueryableAsync();

        return await (from salesSku in salesSkus
                      join salesSpu in salesSpus on salesSku.SalesSpuId equals salesSpu.Id into salesSpuGroup
                      from salesSpu in salesSpuGroup.DefaultIfEmpty()
                      where salesSpuIds.Contains(salesSku.SalesSpuId)
                      select new SkuRangeDto
                      {
                          SalesSkuId = salesSku.Id,
                          SalesSpuId = salesSku.SalesSpuId,
                          SalesSpuCode = salesSpu == null ? null : salesSpu.Code,
                          SalesSpuName = salesSpu == null ? null : salesSpu.Name,
                          KeyAttributes = salesSku.KeyAttributes,
                          OtherAttributes = salesSku.OtherAttributes,
                          SpuAttributes = salesSpu == null ? null : salesSpu.Attributes,
                      }).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SpuSummaryDto> GetSpuSummaryAsync(long? spuId, CancellationToken cancellationToken = default)
    {
        Spu? spu = spuId is null ? null : await _spuRepository.FindAsync(spuId.Value, false, cancellationToken);

        if (spu is null)
        {
            throw new ApiException("产品不存在!");
        }

        return new SpuSummaryDto
        {
            ProductType = spu.ProductType,
            Code = spu.Code,
            Name = spu.Name,
            Skus = await GetListBySpuIdsAsync(spu.Id, cancellationToken),
        };
    }

    /// <inheritdoc />
    public async Task<SpuSummaryDto> GetSalesSpuSummaryAsync(long? salesSpuId, CancellationToken cancellationToken = default)
    {
        SalesSpu? salesSpu = salesSpuId is null ? null : await _salesSpuRepository.FindAsync(salesSpuId.Value, false, cancellationToken);

        if (salesSpu is null)
        {
            throw new ApiException("销售产品不存在!");
        }

        return new SpuSummaryDto
        {
            ProductType = salesSpu.ProductType,
            Code = salesSpu.Code,
            Name = salesSpu.Name,
            Skus = await GetListBySalesSpuIdsAsync(salesSpu.Id, cancellationToken),
        };
    }
}

