using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Skus.Queries;
using MXERP.Domain.Currencies;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.SpuBrands;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.TaxRates;
using MXERP.Domain.Units;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;
using Snow.Exceptions;

namespace MXERP.Infrastructure.Skus;

/// <summary>
/// Sku 查询服务
/// </summary>
/// <remarks>
/// <para>区间查询部分对应 Java 侧 BasicQueryServiceImpl 的 getListBySpuIds / getListBySalesSpuIds,
/// SQL 是 Sku LEFT JOIN Spu(或 SalesSku LEFT JOIN SalesSpu) 后把度数属性原样带出, 没有 ORDER BY,
/// 这里用同样的 LEFT JOIN 形态, 也不加排序。</para>
/// <para>模块查询部分对应 Java 侧 SkuQueryService, SQL 是 Sku LEFT JOIN Spu / Supplier / SpuBrand
/// 以及 COALESCE 后的 Currency / Unit / TaxRate。</para>
/// </remarks>
[ScopedService]
public sealed class SkuQueryService : ISkuQueryService
{
    /// <summary>
    /// 属性键名白名单, 防止拼接到 JSON_VALUE 路径时被注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

    private readonly IReadOnlyRepository<Sku> _skuRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<SalesSku> _salesSkuRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<SpuBrand> _spuBrandRepository;
    private readonly IReadOnlyRepository<Currency> _currencyRepository;
    private readonly IReadOnlyRepository<Unit> _unitRepository;
    private readonly IReadOnlyRepository<TaxRate> _taxRateRepository;
        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is Snow.EntityFrameworkCore.EfUnitOfWork unitOfWork
            ? unitOfWork.GetDbContext<MXERPDbContext>()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuRepository">Sku 只读仓储</param>
    /// <param name="spuRepository">产品只读仓储</param>
    /// <param name="salesSkuRepository">销售Sku只读仓储</param>
    /// <param name="salesSpuRepository">销售产品只读仓储</param>
    /// <param name="supplierRepository">供应商只读仓储</param>
    /// <param name="spuBrandRepository">产品品牌只读仓储</param>
    /// <param name="currencyRepository">币种只读仓储</param>
    /// <param name="unitRepository">单位只读仓储</param>
    /// <param name="taxRateRepository">税率只读仓储</param>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SkuQueryService(
        IReadOnlyRepository<Sku> skuRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<SalesSku> salesSkuRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<SpuBrand> spuBrandRepository,
        IReadOnlyRepository<Currency> currencyRepository,
        IReadOnlyRepository<Unit> unitRepository,
        IReadOnlyRepository<TaxRate> taxRateRepository,
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
    {
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
        _salesSkuRepository = salesSkuRepository;
        _salesSpuRepository = salesSpuRepository;
        _supplierRepository = supplierRepository;
        _spuBrandRepository = spuBrandRepository;
        _currencyRepository = currencyRepository;
        _unitRepository = unitRepository;
        _taxRateRepository = taxRateRepository;
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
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
        Spu? spu = spuId is null ? null : await _spuRepository.FindAsync(spuId.Value, cancellationToken);

        if (spu is null)
        {
            throw new UserFriendlyException("产品不存在!");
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
        SalesSpu? salesSpu = salesSpuId is null ? null : await _salesSpuRepository.FindAsync(salesSpuId.Value, cancellationToken);

        if (salesSpu is null)
        {
            throw new UserFriendlyException("销售产品不存在!");
        }

        return new SpuSummaryDto
        {
            ProductType = salesSpu.ProductType,
            Code = salesSpu.Code,
            Name = salesSpu.Name,
            Skus = await GetListBySalesSpuIdsAsync(salesSpu.Id, cancellationToken),
        };
    }

    /// <inheritdoc />
    public async Task<SkuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SkuDto> queryable = await BuildDtoQueryableAsync(null, cancellationToken);

        return await queryable.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuDto>> GetListBySpuIdAsync(long spuId, CancellationToken cancellationToken = default)
    {
        IQueryable<SkuDto> queryable = await BuildDtoQueryableAsync(null, cancellationToken);

        // 与 Java 一致: 无排序
        return await queryable.Where(x => x.SpuId == spuId).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SkuDto>> GetPageAsync(GetPageSkusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SkuDto> queryable = await BuildDtoQueryableAsync(query.KeyAttributes, cancellationToken);

        if (!string.IsNullOrWhiteSpace(query.ProductType))
        {
            string productType = query.ProductType;
            queryable = queryable.Where(x => x.ProductType == productType);
        }

        if (query.SpuId is > 0)
        {
            long spuId = query.SpuId.Value;
            queryable = queryable.Where(x => x.SpuId == spuId);
        }

        if (!string.IsNullOrWhiteSpace(query.Opc))
        {
            string opc = query.Opc!;
            queryable = queryable.Where(x => x.Opc != null && x.Opc.Contains(opc));
        }

        if (query.SupplierId is > 0)
        {
            long supplierId = query.SupplierId.Value;
            queryable = queryable.Where(x => x.SupplierId == supplierId);
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SkuDto> items = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SkuDto>(totalCount, items);
    }

    /// <summary>
    /// 构造 Sku 模块查询: Sku + Spu + Supplier + SpuBrand + Currency + Unit + TaxRate
    /// </summary>
    /// <param name="keyAttributes">关键属性过滤条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 传输对象查询</returns>
    /// <remarks>
    /// 币种/单位/税率与 Java 一致取 COALESCE(Sku 侧, Spu 侧), 因为 Sku 侧允许为空;
    /// 采购价格按 Java 的 CASE WHEN 语义: Sku 侧有值优先, 否则回落到 Spu。
    /// </remarks>
    private async Task<IQueryable<SkuDto>> BuildDtoQueryableAsync(Dictionary<string, string?>? keyAttributes, CancellationToken cancellationToken)
    {
        IQueryable<Sku> skus = await BuildSkuQueryableAsync(keyAttributes, cancellationToken);
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<SpuBrand> brands = await _spuBrandRepository.GetQueryableAsync();
        IQueryable<Currency> currencies = await _currencyRepository.GetQueryableAsync();
        IQueryable<Unit> units = await _unitRepository.GetQueryableAsync();
        IQueryable<TaxRate> taxRates = await _taxRateRepository.GetQueryableAsync();

        return from sku in skus
               join spu in spus on sku.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in suppliers on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join brand in brands on (spu == null ? (long?)null : spu.BrandId) equals (long?)brand.Id into brandGroup
               from brand in brandGroup.DefaultIfEmpty()
               join currency in currencies on (sku.CurrencyId ?? (spu == null ? (long?)null : spu.CurrencyId)) equals (long?)currency.Id into currencyGroup
               from currency in currencyGroup.DefaultIfEmpty()
               join unit in units on (sku.UnitId ?? (spu == null ? (long?)null : spu.UnitId)) equals (long?)unit.Id into unitGroup
               from unit in unitGroup.DefaultIfEmpty()
               join taxRate in taxRates on (sku.TaxRateId ?? (spu == null ? (long?)null : spu.TaxRateId)) equals (long?)taxRate.Id into taxRateGroup
               from taxRate in taxRateGroup.DefaultIfEmpty()
               select new SkuDto
               {
                   Id = sku.Id,
                   ProductType = sku.ProductType,
                   SupplierId = spu == null ? 0L : spu.SupplierId,
                   SupplierCode = supplier == null ? string.Empty : supplier.Code,
                   SupplierName = supplier == null ? string.Empty : supplier.Name,
                   BrandId = spu == null ? null : spu.BrandId,
                   BrandCode = brand == null ? null : brand.Code,
                   BrandName = brand == null ? null : brand.Name,
                   SpuId = sku.SpuId,
                   SpuCode = spu == null ? string.Empty : spu.Code,
                   SpuName = spu == null ? string.Empty : spu.Name,
                   SpuDescription = spu == null ? null : spu.Description,
                   Opc = sku.Opc,
                   PurchasePrice = sku.PurchasePrice ?? (spu == null ? null : spu.PurchasePrice),
                   CurrencyId = sku.CurrencyId ?? (spu == null ? null : spu.CurrencyId),
                   CurrencyCode = currency == null ? null : currency.Code,
                   CurrencyName = currency == null ? null : currency.Name,
                   UnitId = sku.UnitId ?? (spu == null ? null : spu.UnitId),
                   UnitCode = unit == null ? null : unit.Code,
                   UnitName = unit == null ? null : unit.Name,
                   TaxRateId = sku.TaxRateId ?? (spu == null ? null : spu.TaxRateId),
                   TaxRateCode = taxRate == null ? null : taxRate.Code,
                   TaxRateName = taxRate == null ? null : taxRate.Name,
                   Moq = sku.Moq,
                   Disabled = sku.Disabled,
                   SpuAttributes = spu == null ? null : spu.Attributes,
                   KeyAttributes = sku.KeyAttributes,
                   OtherAttributes = sku.OtherAttributes,
                   CreatorId = sku.CreatorId,
                   Creator = sku.Creator,
                   CreationTime = sku.CreationTime,
                   LastModifierId = sku.LastModifierId,
                   LastModifier = sku.LastModifier,
                   LastModificationTime = sku.LastModificationTime,
               };
    }

    /// <summary>
    /// 构造 Sku 侧查询, 需要按关键属性过滤时走原生 SQL
    /// </summary>
    /// <param name="keyAttributes">关键属性过滤条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 查询</returns>
    /// <remarks>
    /// EF Core 没有 JsonValue 函数, JSON_VALUE 逐键精确匹配只能走原生 SQL,
    /// 与 Java 侧 JSON_VALUE(s.KeyAttributes, CONCAT('$.', key)) = value 等价。
    /// 键名先过白名单正则, 值一律参数化。
    /// </remarks>
    private async Task<IQueryable<Sku>> BuildSkuQueryableAsync(Dictionary<string, string?>? keyAttributes, CancellationToken cancellationToken)
    {
        if (keyAttributes is null || keyAttributes.Count == 0)
        {
            return await _skuRepository.GetQueryableAsync();
        }

        List<string> conditions = ["IsDeleted = 0"];
        List<object> parameters = [];
        foreach (KeyValuePair<string, string?> pair in keyAttributes)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || !AttributeKeyPattern.IsMatch(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
            {
                continue;
            }

            conditions.Add("JSON_VALUE(KeyAttributes, '$." + pair.Key + "') = {" + parameters.Count + "}");
            parameters.Add(pair.Value!);
        }

        if (parameters.Count == 0)
        {
            return await _skuRepository.GetQueryableAsync();
        }

        string sql = "SELECT * FROM Sku WHERE " + string.Join(" AND ", conditions);
        MXERPDbContext dbContext = DbContext;
        cancellationToken.ThrowIfCancellationRequested();

        return dbContext.Set<Sku>().FromSqlRaw(sql, parameters.ToArray()).AsNoTracking();
    }
}
