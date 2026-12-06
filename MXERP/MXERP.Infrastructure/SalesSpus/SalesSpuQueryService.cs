using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.Common.Contracts;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Domain.Attachments;
using MXERP.Domain.Routings;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Domain.WorkSteps;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;
using CompanyEntity = MXERP.Domain.Companies.Company;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;

namespace MXERP.Infrastructure.SalesSpus;

/// <summary>
/// 销售产品查询服务实现: 对应 Java 侧 SalesSpuQueryServiceImpl + SalesSpuQueryMapper.xml
/// <para>主表左连接公司与其币种(币种挂在公司上, 与 Java 一致)。</para>
/// <para>分配项/工序/路线按主表Id批量回填, 避免 MyBatis 嵌套 select 的 N+1。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class SalesSpuQueryService : ISalesSpuQueryService
{
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<CompanyEntity> _companyRepository;
    private readonly IReadOnlyRepository<CurrencyEntity> _currencyRepository;
    private readonly IReadOnlyRepository<SalesSpuAssignItem> _assignItemRepository;
    private readonly IReadOnlyRepository<SalesSpuWorkStep> _workStepLinkRepository;
    private readonly IReadOnlyRepository<SalesSpuRouting> _routingLinkRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<WorkStep> _workStepRepository;
    private readonly IReadOnlyRepository<Routing> _routingRepository;
    private readonly IAttachmentQueryService _attachmentQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="currencyRepository">币种仓储</param>
    /// <param name="assignItemRepository">分配项仓储</param>
    /// <param name="workStepLinkRepository">销售产品工序关联仓储</param>
    /// <param name="routingLinkRepository">销售产品路线关联仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="routingRepository">工艺路线仓储</param>
    /// <param name="attachmentQueryService">附件查询服务</param>
    public SalesSpuQueryService(
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<CompanyEntity> companyRepository,
        IReadOnlyRepository<CurrencyEntity> currencyRepository,
        IReadOnlyRepository<SalesSpuAssignItem> assignItemRepository,
        IReadOnlyRepository<SalesSpuWorkStep> workStepLinkRepository,
        IReadOnlyRepository<SalesSpuRouting> routingLinkRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<WorkStep> workStepRepository,
        IReadOnlyRepository<Routing> routingRepository,
        IAttachmentQueryService attachmentQueryService)
    {
        _salesSpuRepository = salesSpuRepository;
        _companyRepository = companyRepository;
        _currencyRepository = currencyRepository;
        _assignItemRepository = assignItemRepository;
        _workStepLinkRepository = workStepLinkRepository;
        _routingLinkRepository = routingLinkRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _workStepRepository = workStepRepository;
        _routingRepository = routingRepository;
        _attachmentQueryService = attachmentQueryService;
    }

    /// <inheritdoc />
    public async Task<SalesSpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSpuJoinShape> queryable = await BuildJoinQueryAsync(cancellationToken);
        SalesSpuDto? dto = await queryable
            .Where(x => x.SalesSpu.Id == id)
            .ProjectToType<SalesSpuDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillChildrenAsync([dto], cancellationToken);
        await FillAttachmentsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<SalesSpuDto?> GetByProductTypeAndCompanyIdAndCodeAsync(string productType, long companyId, string code, CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSpuJoinShape> queryable = await BuildJoinQueryAsync(cancellationToken);
        SalesSpuDto? dto = await queryable
            .Where(x => x.SalesSpu.ProductType == productType && x.SalesSpu.CompanyId == companyId && x.SalesSpu.Code == code)
            .ProjectToType<SalesSpuDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillChildrenAsync([dto], cancellationToken);
        await FillAttachmentsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSpuDto>> GetPageAsync(GetPageSalesSpusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SalesSpuJoinShape> queryable = await BuildJoinQueryAsync(cancellationToken);
        IQueryable<SalesSpuJoinShape> filtered = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.SalesSpu.ProductType == query.ProductType!)
            .WhereIf(query.CompanyId.HasValue && query.CompanyId.Value > 0, x => x.SalesSpu.CompanyId == query.CompanyId!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(query.Code), x => x.SalesSpu.Code.Contains(query.Code!));

        if (query.SpuId.HasValue && query.SpuId.Value > 0)
        {
            long spuId = query.SpuId.Value;
            IQueryable<SalesSpuAssignItem> assignItems = await _assignItemRepository.GetQueryableAsync();
            filtered = filtered.Where(x => assignItems.Any(a => a.SalesSpuId == x.SalesSpu.Id && a.SpuId == spuId));
        }

        if (query.WarehouseId.HasValue && query.WarehouseId.Value > 0)
        {
            long warehouseId = query.WarehouseId.Value;
            IQueryable<SalesSpuAssignItem> assignItems = await _assignItemRepository.GetQueryableAsync();
            filtered = filtered.Where(x => assignItems.Any(a => a.SalesSpuId == x.SalesSpu.Id && a.WarehouseId == warehouseId));
        }

        long totalCount = await filtered.LongCountAsync(cancellationToken);

        List<SalesSpuDto> dtos = await filtered
            .OrderByDescending(x => x.SalesSpu.CreationTime)
            .ThenByDescending(x => x.SalesSpu.Id)
            .PageBy(query)
            .ProjectToType<SalesSpuDto>()
            .ToListAsync(cancellationToken);

        await FillChildrenAsync(dtos, cancellationToken);
        await FillAttachmentsAsync(dtos, cancellationToken);
        return new PagedResultDto<SalesSpuDto>(totalCount, dtos);
    }

    /// <inheritdoc />
    public async Task<List<SalesSpuDto>> GetListAsync(GetSalesSpusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<long> ids = query.ParseIds();
        List<string> codes = query.ParseCodes();

        IQueryable<SalesSpuJoinShape> queryable = await BuildJoinQueryAsync(cancellationToken);
        IQueryable<SalesSpuJoinShape> filtered = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.SalesSpu.ProductType == query.ProductType!)
            .WhereIf(query.CompanyId.HasValue && query.CompanyId.Value > 0, x => x.SalesSpu.CompanyId == query.CompanyId!.Value);

        if (!string.IsNullOrWhiteSpace(query.Code))
        {
            // 与 Java SalesSpuQueryMapper.getList 一致: 模糊匹配代码, 或命中 uniqueValues 解析出的 Id
            string code = query.Code!;
            bool hasIds = ids.Count > 0;
            filtered = filtered.Where(x => x.SalesSpu.Code.Contains(code) || (hasIds && ids.Contains(x.SalesSpu.Id)));
        }

        List<SalesSpuDto> dtos = await filtered
            .OrderByDescending(x => ids.Contains(x.SalesSpu.Id))
            .ThenBy(x => x.SalesSpu.Code)
            .ProjectToType<SalesSpuDto>()
            .ToListAsync(cancellationToken);

        await FillChildrenAsync(dtos, cancellationToken);
        await FillAttachmentsAsync(dtos, cancellationToken);
        return dtos;
    }

    /// <inheritdoc />
    public async Task<List<ComboBoxItemDto>> GetComboBoxItemsAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSpu> salesSpus = await _salesSpuRepository.GetQueryableAsync();

        return await salesSpus
            .Select(x => x.Code)
            .Distinct()
            .OrderBy(x => x)
            .Select(x => new ComboBoxItemDto { Value = x, Label = x })
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SalesSpuSpecificInfoDto>> GetSpecificInfosAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        IQueryable<SalesSpuJoinShape> queryable = await BuildJoinQueryAsync(cancellationToken);
        IQueryable<SalesSpuAssignItem> assignItems = await _assignItemRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();

        List<long> idList = [.. ids];

        // Java getSpecificInfos: INNER JOIN SalesSpuAssignItem, 按销售产品代码 + 分配项序列排序
        List<SalesSpuSpecificInfoDto> items = await (from shape in queryable
                                                     join assignItem in assignItems on shape.SalesSpu.Id equals assignItem.SalesSpuId
                                                     join spu in spus on assignItem.SpuId equals spu.Id into spuJoin
                                                     from spu in spuJoin.DefaultIfEmpty()
                                                     join warehouse in warehouses on assignItem.WarehouseId equals warehouse.Id into warehouseJoin
                                                     from warehouse in warehouseJoin.DefaultIfEmpty()
                                                     where idList.Contains(shape.SalesSpu.Id)
                                                     orderby shape.SalesSpu.Code, assignItem.Sequence
                                                     select new SalesSpuSpecificInfoDto
                                                     {
                                                         SalesSpuId = shape.SalesSpu.Id,
                                                         ProductType = shape.SalesSpu.ProductType,
                                                         CompanyId = shape.SalesSpu.CompanyId,
                                                         CompanyCode = shape.Company == null ? string.Empty : shape.Company!.Code,
                                                         CompanyName = shape.Company == null ? string.Empty : shape.Company!.Name,
                                                         Code = shape.SalesSpu.Code,
                                                         Name = shape.SalesSpu.Name,
                                                         Description = shape.SalesSpu.Description,
                                                         BulkOrderPacketInfo = shape.SalesSpu.BulkOrderPacketInfo,
                                                         RetailOrderPacketInfo = shape.SalesSpu.RetailOrderPacketInfo,
                                                         Price = shape.SalesSpu.Price,
                                                         CurrencyCode = shape.Currency == null ? string.Empty : shape.Currency!.Code,
                                                         Attributes = shape.SalesSpu.Attributes,
                                                         Sequence = assignItem.Sequence,
                                                         SpuId = assignItem.SpuId,
                                                         SpuCode = spu == null ? string.Empty : spu.Code,
                                                         SpuName = spu == null ? string.Empty : spu.Name,
                                                         SpuDescription = spu == null ? null : spu.Description,
                                                         WarehouseId = assignItem.WarehouseId,
                                                         WarehouseCode = warehouse == null ? string.Empty : warehouse.Code,
                                                         WarehouseName = warehouse == null ? string.Empty : warehouse.Name,
                                                         IsPriorityCustomized = assignItem.IsPriorityCustomized,
                                                     }).ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            return items;
        }

        List<long> salesSpuIds = [.. items.Select(x => x.SalesSpuId).Distinct()];
        Dictionary<long, List<SalesSpuWorkStepDto>> workSteps = await GetWorkStepsAsync(salesSpuIds, cancellationToken);
        foreach (SalesSpuSpecificInfoDto item in items)
        {
            item.SalesSpuWorkSteps = workSteps.TryGetValue(item.SalesSpuId, out List<SalesSpuWorkStepDto>? steps) ? steps : [];
        }

        return items;
    }

    /// <summary>
    /// 构造「销售产品左连接公司与其币种」的查询
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>可继续拼接的查询</returns>
    private async Task<IQueryable<SalesSpuJoinShape>> BuildJoinQueryAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IQueryable<SalesSpu> salesSpus = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CompanyEntity> companies = await _companyRepository.GetQueryableAsync();
        IQueryable<CurrencyEntity> currencies = await _currencyRepository.GetQueryableAsync();

        return from salesSpu in salesSpus
               join company in companies on salesSpu.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               join currency in currencies on (long?)company.CurrencyId equals currency.Id into currencyJoin
               from currency in currencyJoin.DefaultIfEmpty()
               select new SalesSpuJoinShape
               {
                   SalesSpu = salesSpu,
                   Company = company,
                   Currency = currency,
               };
    }

    /// <summary>
    /// 批量回填分配项/工序/路线
    /// </summary>
    /// <param name="dtos">销售产品响应</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillChildrenAsync(List<SalesSpuDto> dtos, CancellationToken cancellationToken)
    {
        if (dtos.Count == 0)
        {
            return;
        }

        List<long> salesSpuIds = [.. dtos.Select(x => x.Id).Distinct()];

        IQueryable<SalesSpuAssignItem> assignItems = await _assignItemRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();

        List<SalesSpuAssignItemDto> assignItemDtos = await (from assignItem in assignItems
                                                            join spu in spus on assignItem.SpuId equals spu.Id into spuJoin
                                                            from spu in spuJoin.DefaultIfEmpty()
                                                            join supplier in suppliers on (long?)spu.SupplierId equals supplier.Id into supplierJoin
                                                            from supplier in supplierJoin.DefaultIfEmpty()
                                                            join warehouse in warehouses on assignItem.WarehouseId equals warehouse.Id into warehouseJoin
                                                            from warehouse in warehouseJoin.DefaultIfEmpty()
                                                            where assignItem.SalesSpuId.HasValue && salesSpuIds.Contains(assignItem.SalesSpuId.GetValueOrDefault())
                                                            orderby assignItem.Sequence
                                                            select new SalesSpuAssignItemDto
                                                            {
                                                                Id = assignItem.Id,
                                                                SalesSpuId = assignItem.SalesSpuId,
                                                                Sequence = assignItem.Sequence,
                                                                SpuId = assignItem.SpuId,
                                                                SpuCode = spu == null ? string.Empty : spu.Code,
                                                                SpuName = spu == null ? string.Empty : spu.Name,
                                                                SpuDescription = spu == null ? null : spu.Description,
                                                                SupplierId = spu == null ? null : spu.SupplierId,
                                                                SupplierCode = supplier == null ? null : supplier.Code,
                                                                SupplierName = supplier == null ? null : supplier.Name,
                                                                SupplierNumber = supplier == null ? null : supplier.Number,
                                                                WarehouseId = assignItem.WarehouseId,
                                                                WarehouseCode = warehouse == null ? string.Empty : warehouse.Code,
                                                                WarehouseName = warehouse == null ? string.Empty : warehouse.Name,
                                                                IsPriorityCustomized = assignItem.IsPriorityCustomized,
                                                            }).ToListAsync(cancellationToken);

        Dictionary<long, List<SalesSpuWorkStepDto>> workStepMap = await GetWorkStepsAsync(salesSpuIds, cancellationToken);
        Dictionary<long, List<SalesSpuRoutingDto>> routingMap = await GetRoutingsAsync(salesSpuIds, cancellationToken);

        foreach (SalesSpuDto dto in dtos)
        {
            dto.SalesSpuAssignItems = assignItemDtos.Where(x => x.SalesSpuId == dto.Id).ToList();
            dto.SalesSpuWorkSteps = workStepMap.TryGetValue(dto.Id, out List<SalesSpuWorkStepDto>? steps) ? steps : [];
            dto.SalesSpuRoutings = routingMap.TryGetValue(dto.Id, out List<SalesSpuRoutingDto>? routings) ? routings : [];
        }
    }

    /// <summary>
    /// 按销售产品Id分组取工序行(序列取工序表上的序列, 与 Java 一致)
    /// </summary>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品Id -> 工序行</returns>
    private async Task<Dictionary<long, List<SalesSpuWorkStepDto>>> GetWorkStepsAsync(IReadOnlyCollection<long> salesSpuIds, CancellationToken cancellationToken)
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        List<long> idList = [.. salesSpuIds];
        IQueryable<SalesSpuWorkStep> links = await _workStepLinkRepository.GetQueryableAsync();
        IQueryable<WorkStep> workSteps = await _workStepRepository.GetQueryableAsync();

        List<SalesSpuWorkStepDto> rows = await (from link in links
                                                join workStep in workSteps on link.WorkStepId equals workStep.Id into workStepJoin
                                                from workStep in workStepJoin.DefaultIfEmpty()
                                                where link.SalesSpuId.HasValue && idList.Contains(link.SalesSpuId.GetValueOrDefault())
                                                orderby workStep.Sequence
                                                select new SalesSpuWorkStepDto
                                                {
                                                    Id = link.Id,
                                                    SalesSpuId = link.SalesSpuId,
                                                    WorkStepId = link.WorkStepId,
                                                    Sequence = workStep.Sequence,
                                                    WorkStepCode = workStep == null ? string.Empty : workStep.Code,
                                                    WorkStepName = workStep == null ? string.Empty : workStep.Name,
                                                }).ToListAsync(cancellationToken);

        return rows
            .Where(x => x.SalesSpuId.HasValue)
            .GroupBy(x => x.SalesSpuId!.Value)
            .ToDictionary(x => x.Key, x => x.ToList());
    }

    /// <summary>
    /// 按销售产品Id分组取路线行
    /// </summary>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品Id -> 路线行</returns>
    private async Task<Dictionary<long, List<SalesSpuRoutingDto>>> GetRoutingsAsync(IReadOnlyCollection<long> salesSpuIds, CancellationToken cancellationToken)
    {
        if (salesSpuIds.Count == 0)
        {
            return [];
        }

        List<long> idList = [.. salesSpuIds];
        IQueryable<SalesSpuRouting> links = await _routingLinkRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Routing> routings = await _routingRepository.GetQueryableAsync();

        List<SalesSpuRoutingDto> rows = await (from link in links
                                               join spu in spus on link.SpuId equals spu.Id into spuJoin
                                               from spu in spuJoin.DefaultIfEmpty()
                                               join routing in routings on link.RoutingId equals routing.Id into routingJoin
                                               from routing in routingJoin.DefaultIfEmpty()
                                               where link.SalesSpuId.HasValue && idList.Contains(link.SalesSpuId.GetValueOrDefault())
                                               orderby spu.Code, link.Id
                                               select new SalesSpuRoutingDto
                                               {
                                                   Id = link.Id,
                                                   SalesSpuId = link.SalesSpuId,
                                                   SpuId = link.SpuId,
                                                   SpuCode = spu == null ? string.Empty : spu.Code,
                                                   SpuName = spu == null ? string.Empty : spu.Name,
                                                   RoutingId = link.RoutingId,
                                                   RoutingCode = routing == null ? string.Empty : routing.Code,
                                                   RoutingName = routing == null ? string.Empty : routing.Name,
                                               }).ToListAsync(cancellationToken);

        return rows
            .Where(x => x.SalesSpuId.HasValue)
            .GroupBy(x => x.SalesSpuId!.Value)
            .ToDictionary(x => x.Key, x => x.ToList());
    }

    /// <summary>
    /// 批量回填附件与打标附件Id
    /// </summary>
    /// <param name="dtos">销售产品响应</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillAttachmentsAsync(List<SalesSpuDto> dtos, CancellationToken cancellationToken)
    {
        foreach (SalesSpuDto dto in dtos)
        {
            List<AttachmentDto> attachments = await _attachmentQueryService.GetListByOwnerAsync(
                nameof(AttachmentOwnerTypeEnum.SalesLens), dto.Id, cancellationToken);
            dto.AttachmentIds = [.. attachments.Select(x => x.Id)];

            List<AttachmentDto> markingAttachments = await _attachmentQueryService.GetListByOwnerAsync(
                nameof(AttachmentOwnerTypeEnum.SalesLensMarking), dto.Id, cancellationToken);
            dto.MarkingAttachmentIds = [.. markingAttachments.Select(x => x.Id)];
        }
    }
}
