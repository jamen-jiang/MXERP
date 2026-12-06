using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.Common.Contracts;
using MXERP.Application.LeaveStockOrders.Queries;
using MXERP.Application.Stores.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.ExpressOrders;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveStockOrders;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.LeaveStockOrders;

/// <summary>
/// 出库单查询服务
/// </summary>
/// <remarks>
/// 与 Java 侧 LeaveStockOrderQueryServiceImpl + LeaveStockOrderQueryMapper.xml 对齐:
/// 关联号(RelationNumber)与产品列表(SkuItems)都是聚合拼接串, 由本服务在投影后回填。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class LeaveStockOrderQueryService : ILeaveStockOrderQueryService
{
    private readonly IReadOnlyRepository<LeaveStockOrder> _leaveStockOrderRepository;
    private readonly IReadOnlyRepository<LeaveStockOrderItem> _leaveStockOrderItemRepository;
    private readonly IReadOnlyRepository<LeaveStockOrderRelation> _leaveStockOrderRelationRepository;
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatchRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchItem> _leaveStockBatchItemRepository;
    private readonly IReadOnlyRepository<RetailOrder> _retailOrderRepository;
    private readonly IReadOnlyRepository<ExpressOrder> _expressOrderRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Sku> _skuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockOrderRepository">出库单仓储</param>
    /// <param name="leaveStockOrderItemRepository">出库单项仓储</param>
    /// <param name="leaveStockOrderRelationRepository">出库单关联仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockBatchItemRepository">出库批次项仓储</param>
    /// <param name="retailOrderRepository">散镜订单仓储</param>
    /// <param name="expressOrderRepository">快递单仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="skuRepository">产品Sku仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public LeaveStockOrderQueryService(
        IReadOnlyRepository<LeaveStockOrder> leaveStockOrderRepository,
        IReadOnlyRepository<LeaveStockOrderItem> leaveStockOrderItemRepository,
        IReadOnlyRepository<LeaveStockOrderRelation> leaveStockOrderRelationRepository,
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatchRepository,
        IReadOnlyRepository<LeaveStockBatchItem> leaveStockBatchItemRepository,
        IReadOnlyRepository<RetailOrder> retailOrderRepository,
        IReadOnlyRepository<ExpressOrder> expressOrderRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Sku> skuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<Company> companyRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _leaveStockOrderRepository = leaveStockOrderRepository;
        _leaveStockOrderItemRepository = leaveStockOrderItemRepository;
        _leaveStockOrderRelationRepository = leaveStockOrderRelationRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockBatchItemRepository = leaveStockBatchItemRepository;
        _retailOrderRepository = retailOrderRepository;
        _expressOrderRepository = expressOrderRepository;
        _storeRepository = storeRepository;
        _spuRepository = spuRepository;
        _skuRepository = skuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _companyRepository = companyRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<LeaveStockOrderDto?> GetByIdOrNumberAsync(long? id, string? number, CancellationToken cancellationToken = default)
    {
        if (id is null && string.IsNullOrWhiteSpace(number))
        {
            return null;
        }

        IQueryable<LeaveStockOrder> queryable = await _leaveStockOrderRepository.GetQueryableAsync();

        if (id is not null && !string.IsNullOrWhiteSpace(number))
        {
            queryable = queryable.Where(x => x.Id == id.Value || x.Number == number);
        }
        else if (id is not null)
        {
            queryable = queryable.Where(x => x.Id == id.Value);
        }
        else
        {
            queryable = queryable.Where(x => x.Number == number);
        }

        LeaveStockOrderDto? dto = await queryable.ProjectToType<LeaveStockOrderDto>().FirstOrDefaultAsync(cancellationToken);
        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync([dto], cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        IQueryable<LeaveStockOrder> queryable = await _leaveStockOrderRepository.GetQueryableAsync();

        List<LeaveStockOrderDto> list = await queryable
            .Where(x => idList.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<LeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockOrderItemDto>> GetItemListAsync(long leaveStockOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockOrderItemJoinShape> queryable = await BuildItemQueryAsync([leaveStockOrderId]);

        return await queryable.ProjectToType<LeaveStockOrderItemDto>().ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpuUsageMonthItemDto>> GetUsageByMonthAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        IReadOnlyCollection<string> types,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockOrder> orderQueryable = await _leaveStockOrderRepository.GetQueryableAsync();
        IQueryable<LeaveStockOrderItem> itemQueryable = await _leaveStockOrderItemRepository.GetQueryableAsync();

        List<string> typeList = types.ToList();

        // Java: 只统计已完成(FinishedTime 落在区间内)的出库单, 区间为左闭右开
        IQueryable<UsageRow> joined =
            from order in orderQueryable
            join item in itemQueryable on order.Id equals item.LeaveStockOrderId
            where order.FinishedTime != null
                && order.FinishedTime >= startDate
                && order.FinishedTime < endDate
                && order.ProductType == productType
            select new UsageRow
            {
                SpuId = item.SpuId,
                SkuId = item.SkuId,
                WarehouseId = item.WarehouseId,
                BusinessType = order.BusinessType,
                Month = order.FinishedTime!.Value.Month,
                Qty = item.Qty,
            };

        if (spuId is not null)
        {
            joined = joined.Where(x => x.SpuId == spuId.Value);
        }

        if (warehouseId is not null)
        {
            joined = joined.Where(x => x.WarehouseId == warehouseId.Value);
        }

        if (typeList.Count > 0)
        {
            joined = joined.Where(x => typeList.Contains(x.BusinessType));
        }

        IQueryable<UsageRow> aggregated = joined
            .GroupBy(x => new { x.SpuId, x.SkuId, x.WarehouseId, x.Month })
            .Select(g => new UsageRow
            {
                SpuId = g.Key.SpuId,
                SkuId = g.Key.SkuId,
                WarehouseId = g.Key.WarehouseId,
                Month = g.Key.Month,
                Qty = g.Sum(x => x.Qty),
            });

        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Sku> skuQueryable = await _skuRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        IQueryable<SpuUsageMonthItemDto> resultQuery =
            from row in aggregated
            join spu in spuQueryable on row.SpuId equals spu.Id into spuJoin
            from spu in spuJoin.DefaultIfEmpty()
            join sku in skuQueryable on row.SkuId equals sku.Id into skuJoin
            from sku in skuJoin.DefaultIfEmpty()
            join warehouse in warehouseQueryable on row.WarehouseId equals warehouse.Id into warehouseJoin
            from warehouse in warehouseJoin.DefaultIfEmpty()
            orderby row.Month, spu.Code, warehouse.Code
            select new SpuUsageMonthItemDto
            {
                Month = row.Month,
                SkuInfo = new SkuInfoDto
                {
                    SpuId = row.SpuId,
                    SkuId = row.SkuId,
                    WarehouseId = row.WarehouseId,
                    SpuCode = spu == null ? null : spu.Code,
                    SpuName = spu == null ? null : spu.Name,
                    SpuAttributes = spu == null ? null : spu.Attributes,
                    SkuAttributes = sku == null ? null : sku.KeyAttributes,
                    WarehouseCode = warehouse == null ? null : warehouse.Code,
                    WarehouseName = warehouse == null ? null : warehouse.Name,
                    Qty = row.Qty,
                },
            };

        return await resultQuery.ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<LeaveStockOrderDto>> GetPageAsync(GetPageLeaveStockOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockOrder> queryable = await _leaveStockOrderRepository.GetQueryableAsync();
        IQueryable<LeaveStockOrderItem> itemQueryable = await _leaveStockOrderItemRepository.GetQueryableAsync();
        IQueryable<LeaveStockOrderRelation> relationQueryable = await _leaveStockOrderRelationRepository.GetQueryableAsync();

        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType)
            .WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.RelationType), x => x.RelationType == query.RelationType)
            .WhereIf(!string.IsNullOrWhiteSpace(query.BusinessType), x => x.BusinessType == query.BusinessType)
            .WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart)
            .WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd)
            .WhereIf(query.FinishedTimeStart is not null, x => x.FinishedTime >= query.FinishedTimeStart)
            .WhereIf(query.FinishedTimeEnd is not null, x => x.FinishedTime <= query.FinishedTimeEnd)
            .WhereIf(!string.IsNullOrWhiteSpace(query.CreatedByName), x => x.Creator.Contains(query.CreatedByName!));

        // 状态: 传了就等值过滤, 没传默认排除已取消(与 Java 一致)
        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status)
            .WhereIf(string.IsNullOrWhiteSpace(query.Status), x => x.Status != nameof(LeaveStockOrderStatusEnum.Canceled));

        // 关联号: 出库单项 -> 出库单关联 存在匹配
        if (!string.IsNullOrWhiteSpace(query.RelationNumber))
        {
            IQueryable<long?> matchedItemIds =
                from relation in relationQueryable
                where relation.RelationNumber.Contains(query.RelationNumber!)
                select relation.LeaveStockOrderItemId;

            IQueryable<long?> matchedOrderIds =
                from item in itemQueryable
                where matchedItemIds.Contains(item.Id)
                select item.LeaveStockOrderId;

            queryable = queryable.Where(x => matchedOrderIds.Contains(x.Id));
        }

        // 产品 / 仓库: 出库单项存在匹配
        if (query.SpuId is not null)
        {
            IQueryable<long?> matchedOrderIds =
                from item in itemQueryable
                where item.SpuId == query.SpuId.Value
                select item.LeaveStockOrderId;

            queryable = queryable.Where(x => matchedOrderIds.Contains(x.Id));
        }

        if (query.WarehouseId is not null)
        {
            IQueryable<long?> matchedOrderIds =
                from item in itemQueryable
                where item.WarehouseId == query.WarehouseId.Value
                select item.LeaveStockOrderId;

            queryable = queryable.Where(x => matchedOrderIds.Contains(x.Id));
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<LeaveStockOrderDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<LeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return new PagedResultDto<LeaveStockOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<SortingDataDto>> GetSortingDataAsync(string waveCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(waveCode))
        {
            return [];
        }

        // 分支 1: 20 位波次号, 第 12-16 位是客户代码
        if (waveCode.Length == 20)
        {
            string customerCode = waveCode.Substring(11, 5);
            StoreDto? store = await GetStoreAsync(customerCode, cancellationToken);
            if (store is not null)
            {
                return [BuildSingleSortingData(waveCode, waveCode, customerCode)];
            }
        }

        // 分支 2: SF 开头的顺丰快递单号
        if (waveCode.Length >= 2 && waveCode[..2].Equals("SF", StringComparison.OrdinalIgnoreCase))
        {
            ExpressOrderRow? expressOrder = await GetExpressOrderAsync(waveCode, cancellationToken);
            if (expressOrder is null)
            {
                throw new UserFriendlyException($"快递单号{waveCode}不存在!");
            }

            return [BuildSingleSortingData(waveCode, expressOrder.Number, expressOrder.CustomerCode)];
        }

        // 分支 3: 出库批次号 / 客户采购单号
        return await BuildSortingFromBatchesAsync(waveCode, cancellationToken);
    }

    /// <summary>
    /// 回填出库单的明细: 产品列表、关联号、审计日志
    /// </summary>
    /// <param name="list">出库单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<LeaveStockOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();

        IQueryable<LeaveStockOrderItemJoinShape> itemQueryable = await BuildItemQueryAsync(ids);

        ILookup<long, LeaveStockOrderItemDto> itemLookup = (await itemQueryable
            .ProjectToType<LeaveStockOrderItemDto>()
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.LeaveStockOrderId);

        ILookup<long, string> relationNumberLookup = await BuildRelationNumberLookupAsync(ids, cancellationToken);

        foreach (LeaveStockOrderDto dto in list)
        {
            List<LeaveStockOrderItemDto> skuInfos = itemLookup[dto.Id].ToList();
            dto.SkuInfos = skuInfos;

            dto.SkuItems = string.Join(" , ", skuInfos
                .Where(x => x.SpuCode is not null && x.WarehouseCode is not null)
                .Select(x => new { x.SpuId, x.WarehouseId, x.SpuCode, x.WarehouseCode })
                .Distinct()
                .Select(x => x.SpuCode + "|" + x.WarehouseCode));

            dto.RelationNumber = string.Join(" , ", relationNumberLookup[dto.Id]);

            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(LeaveStockOrder), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 构建出库单项的关联号查找表
    /// </summary>
    /// <param name="ids">出库单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>按出库单Id分组的关联号</returns>
    private async Task<ILookup<long, string>> BuildRelationNumberLookupAsync(List<long> ids, CancellationToken cancellationToken)
    {
        IQueryable<LeaveStockOrderItem> itemQueryable = await _leaveStockOrderItemRepository.GetQueryableAsync();
        IQueryable<LeaveStockOrderRelation> relationQueryable = await _leaveStockOrderRelationRepository.GetQueryableAsync();

        List<RelationNumberRow> rows = await (
            from item in itemQueryable
            join relation in relationQueryable on item.Id equals relation.LeaveStockOrderItemId
            where item.LeaveStockOrderId != null && ids.Contains(item.LeaveStockOrderId.Value)
            where !string.IsNullOrEmpty(relation.RelationNumber)
            select new RelationNumberRow
            {
                LeaveStockOrderId = item.LeaveStockOrderId!.Value,
                RelationNumber = relation.RelationNumber,
            })
            .ToListAsync(cancellationToken);

        return rows
            .DistinctBy(x => (x.LeaveStockOrderId, x.RelationNumber))
            .ToLookup(x => x.LeaveStockOrderId, x => x.RelationNumber);
    }

    /// <summary>
    /// 构建出库单项查询(左连接产品/供应商/仓库)
    /// </summary>
    /// <param name="leaveStockOrderIds">出库单Id列表</param>
    /// <returns>出库单项查询</returns>
    private async Task<IQueryable<LeaveStockOrderItemJoinShape>> BuildItemQueryAsync(List<long> leaveStockOrderIds)
    {
        IQueryable<LeaveStockOrderItem> itemQueryable = await _leaveStockOrderItemRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        return
            from item in itemQueryable
            where item.LeaveStockOrderId != null && leaveStockOrderIds.Contains(item.LeaveStockOrderId.Value)
            join spu in spuQueryable on item.SpuId equals spu.Id into spuJoin
            from spu in spuJoin.DefaultIfEmpty()
            join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierJoin
            from supplier in supplierJoin.DefaultIfEmpty()
            join warehouse in warehouseQueryable on item.WarehouseId equals warehouse.Id into warehouseJoin
            from warehouse in warehouseJoin.DefaultIfEmpty()
            orderby item.Id
            select new LeaveStockOrderItemJoinShape
            {
                Item = item,
                Spu = spu,
                Supplier = supplier,
                Warehouse = warehouse,
            };
    }

    /// <summary>
    /// 按客户代码取门店(仅用于分拣数据的客户代码校验)
    /// </summary>
    /// <param name="code">客户代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店(可空)</returns>
    private async Task<StoreDto?> GetStoreAsync(string code, CancellationToken cancellationToken)
    {
        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Code == code)
            .ProjectToType<StoreDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// 按单号取快递单
    /// </summary>
    /// <param name="number">快递单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>快递单行(可空)</returns>
    private async Task<ExpressOrderRow?> GetExpressOrderAsync(string number, CancellationToken cancellationToken)
    {
        IQueryable<ExpressOrder> queryable = await _expressOrderRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Number == number)
            .Select(x => new ExpressOrderRow { Number = x.Number, CustomerCode = x.CustomerCode })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// 构建单条分拣数据(仅波次号/运单号/客户代码, 未发送)
    /// </summary>
    /// <param name="waveCode">波次号</param>
    /// <param name="shipmentCode">运单号</param>
    /// <param name="customerCode">客户代码</param>
    /// <returns>分拣数据</returns>
    private static SortingDataDto BuildSingleSortingData(string waveCode, string shipmentCode, string customerCode)
    {
        return new SortingDataDto
        {
            WaveCode = waveCode,
            ShipmentCode = shipmentCode,
            CustomerCode = customerCode,
            IsSendOn = false,
        };
    }

    /// <summary>
    /// 由出库批次构建分拣数据(对应 Java buildSortingFromBatches)
    /// </summary>
    /// <param name="waveCode">出库批次号/客户采购单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分拣数据列表</returns>
    private async Task<List<SortingDataDto>> BuildSortingFromBatchesAsync(string waveCode, CancellationToken cancellationToken)
    {
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatchItem> batchItemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();

        // Java: 先按批次号精确取(不过滤状态), 取不到再按客户采购单号取(排除已取消), 按创建时间倒序
        List<LeaveStockBatch> batches = await batchQueryable
            .Where(x => x.Number == waveCode)
            .ToListAsync(cancellationToken);

        if (batches.Count == 0)
        {
            batches = await batchQueryable
                .Where(x => x.RelationCustomerPONumber == waveCode && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
                .OrderByDescending(x => x.CreationTime)
                .ToListAsync(cancellationToken);
        }

        if (batches.Count == 0)
        {
            return [];
        }

        List<long> batchIds = batches.Select(x => x.Id).ToList();
        List<LeaveStockBatchItem> items = await batchItemQueryable
            .Where(x => x.LeaveStockBatchId != null && batchIds.Contains(x.LeaveStockBatchId.Value))
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            return [];
        }

        LeaveStockBatch firstBatch = batches[0];
        string storeCode = firstBatch.StoreId is null
            ? string.Empty
            : await GetStoreCodeAsync(firstBatch.StoreId.Value, cancellationToken);

        StoreDto? store = await GetStoreAsync(storeCode, cancellationToken);
        if (store is null)
        {
            throw new UserFriendlyException($"门店{storeCode}不存在!");
        }

        ILookup<long, LeaveStockBatchItem> itemLookup = items
            .Where(x => x.LeaveStockBatchId is not null)
            .ToLookup(x => x.LeaveStockBatchId!.Value);

        List<SortingDataDto> result = [];

        // Java: 逐批次(LeaveStockBatchResponse)展开, 每批次内再按 销售产品 分组
        foreach (LeaveStockBatch batch in batches)
        {
            // 散镜订单: AS500 且关联零售订单时, 波次号替换为零售订单流水号
            string number = waveCode;
            if (batch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder)
                && await IsCompanyCodeAsync(batch.CompanyId, "AS500", cancellationToken))
            {
                RetailOrder? retailOrder = await GetRetailOrderAsync(batch.RelationId, cancellationToken);
                if (retailOrder?.SequenceNumber is not null)
                {
                    number = retailOrder.SequenceNumber;
                }
            }

            IEnumerable<IGrouping<string, LeaveStockBatchItem>> groups = itemLookup[batch.Id]
                .GroupBy(x => x.SalesSpuCode ?? string.Empty);

            foreach (IGrouping<string, LeaveStockBatchItem> group in groups)
            {
                LeaveStockBatchItem first = group.First();
                double totalQty = group.Sum(x => x.Qty);
                bool isSendOn = batch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder) && ContainsZhuanJi(batch.Remark);

                result.Add(new SortingDataDto
                {
                    WaveCode = number,
                    ShipmentCode = string.IsNullOrEmpty(batch.RelationCustomerOrderNumber)
                        ? batch.Number
                        : batch.RelationCustomerOrderNumber!,
                    CustomerCode = store.Code,
                    CustomerAddress = store.Address ?? string.Empty,
                    CustomerCityCode = store.CityCode ?? string.Empty,
                    LensCode = first.SalesSpuCode ?? string.Empty,
                    LensName = first.SalesSpuCode ?? string.Empty,
                    TotalQty = totalQty,
                    IsSendOn = isSendOn,
                });
            }
        }

        return result;
    }

    /// <summary>
    /// 按门店Id取门店代码
    /// </summary>
    /// <param name="storeId">门店Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>门店代码, 缺失为空串</returns>
    private async Task<string> GetStoreCodeAsync(long storeId, CancellationToken cancellationToken)
    {
        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == storeId)
            .Select(x => x.Code)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;
    }

    /// <summary>
    /// 按Id取散镜订单
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单(可空)</returns>
    private async Task<RetailOrder?> GetRetailOrderAsync(long id, CancellationToken cancellationToken)
    {
        IQueryable<RetailOrder> queryable = await _retailOrderRepository.GetQueryableAsync();

        return await queryable.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <summary>
    /// 判断公司代码是否等于指定值
    /// </summary>
    /// <param name="companyId">公司Id</param>
    /// <param name="code">公司代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否匹配</returns>
    private async Task<bool> IsCompanyCodeAsync(long companyId, string code, CancellationToken cancellationToken)
    {
        IQueryable<Company> queryable = await _companyRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == companyId)
            .Select(x => x.Code)
            .FirstOrDefaultAsync(cancellationToken) == code;
    }

    /// <summary>
    /// 判断备注是否含转寄
    /// </summary>
    /// <param name="text">文本</param>
    /// <returns>是否含转寄</returns>
    private static bool ContainsZhuanJi(string? text)
    {
        if (text is null)
        {
            return false;
        }

        return text.Contains("转寄") || text.Contains("轉寄");
    }

    /// <summary>
    /// 关联号行
    /// </summary>
    private sealed class RelationNumberRow
    {
        /// <summary>
        /// 出库单Id
        /// </summary>
        public long LeaveStockOrderId { get; set; }

        /// <summary>
        /// 关联号
        /// </summary>
        public string RelationNumber { get; set; } = string.Empty;
    }

    /// <summary>
    /// 月度用量聚合行
    /// </summary>
    private sealed class UsageRow
    {
        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// 产品SkuId
        /// </summary>
        public long SkuId { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public string BusinessType { get; set; } = string.Empty;

        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public double Qty { get; set; }
    }

    /// <summary>
    /// 快递单行
    /// </summary>
    private sealed class ExpressOrderRow
    {
        /// <summary>
        /// 快递单号
        /// </summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// 客户代码
        /// </summary>
        public string CustomerCode { get; set; } = string.Empty;
    }
}
