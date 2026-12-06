using Microsoft.EntityFrameworkCore;
using MXERP.Application.BulkOrderItems.Queries;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Domain.Attachments;
using MXERP.Domain.Brands;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.BulkOrderItems;

/// <summary>
/// 批量订单项查询服务实现: 对齐 Java 侧 BulkOrderItemQueryServiceImpl + BulkOrderItemQueryMapper.xml
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class BulkOrderItemQueryService : IBulkOrderItemQueryService
{
    /// <summary>
    /// 分配判定容差(与 Java mapper 的 0.000000001 一致)
    /// </summary>
    private const double AssignEpsilon = 0.000000001;

    private readonly IReadOnlyRepository<BulkOrderItem> _bulkOrderItemRepository;
    private readonly IReadOnlyRepository<BulkOrder> _bulkOrderRepository;
    private readonly IReadOnlyRepository<BulkOrderItemSalesSku> _bulkOrderItemSalesSkuRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<CustomerSpu> _customerSpuRepository;
    private readonly IReadOnlyRepository<Brand> _brandRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatchRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchItem> _leaveStockBatchItemRepository;
    private readonly IReadOnlyRepository<Attachment> _attachmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemSalesSkuRepository">批量订单项销售Sku仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="brandRepository">品牌仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockBatchItemRepository">出库批次项仓储</param>
    /// <param name="attachmentRepository">附件仓储</param>
    public BulkOrderItemQueryService(
        IReadOnlyRepository<BulkOrderItem> bulkOrderItemRepository,
        IReadOnlyRepository<BulkOrder> bulkOrderRepository,
        IReadOnlyRepository<BulkOrderItemSalesSku> bulkOrderItemSalesSkuRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<CustomerSpu> customerSpuRepository,
        IReadOnlyRepository<Brand> brandRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatchRepository,
        IReadOnlyRepository<LeaveStockBatchItem> leaveStockBatchItemRepository,
        IReadOnlyRepository<Attachment> attachmentRepository)
    {
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemSalesSkuRepository = bulkOrderItemSalesSkuRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _brandRepository = brandRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockBatchItemRepository = leaveStockBatchItemRepository;
        _attachmentRepository = attachmentRepository;
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemResponse>> GetListByBulkOrderIdAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderItemViewShape> queryable = (await BuildViewQueryableAsync(cancellationToken)).Where(x => x.Item.BulkOrderId == bulkOrderId).OrderBy(x => x.Item.Id);
        List<BulkOrderItemViewShape> shapes = await queryable.ToListAsync(cancellationToken);
        List<BulkOrderItemViewModel> models = await FillDetailsAsync(shapes, cancellationToken);

        return models.Select(x => (BulkOrderItemResponse)x.View).ToList();
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetItemListByBulkOrderIdAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        List<long> itemIds = await (await _bulkOrderItemRepository.GetQueryableAsync())
            .Where(x => x.BulkOrderId == bulkOrderId)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return await GetSkuListAsync(itemIds, bulkOrderId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetItemListAsync(long bulkOrderItemId, CancellationToken cancellationToken = default)
    {
        long? bulkOrderId = await (await _bulkOrderItemRepository.GetQueryableAsync())
            .Where(x => x.Id == bulkOrderItemId)
            .Select(x => (long?)x.BulkOrderId)
            .FirstOrDefaultAsync(cancellationToken);

        return await GetSkuListAsync([bulkOrderItemId], bulkOrderId ?? 0L, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BulkOrderItemViewResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        BulkOrderItemViewShape? shape = await (await BuildViewQueryableAsync(cancellationToken)).FirstOrDefaultAsync(x => x.Item.Id == id, cancellationToken);
        if (shape == null)
        {
            return null;
        }

        List<BulkOrderItemViewModel> models = await FillDetailsAsync([shape], cancellationToken);
        return models[0].View;
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemViewResponse>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        List<long> idList = ids.Distinct().ToList();
        List<BulkOrderItemViewShape> shapes = await (await BuildViewQueryableAsync(cancellationToken))
            .Where(x => idList.Contains(x.Item.Id))
            .OrderBy(x => x.Item.Id)
            .ToListAsync(cancellationToken);

        List<BulkOrderItemViewModel> models = await FillDetailsAsync(shapes, cancellationToken);
        return models.Select(x => x.View).ToList();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<BulkOrderItemViewResponse>> GetPageAsync(GetPageBulkOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderItemViewShape> filtered = ApplyFilter(await BuildViewQueryableAsync(cancellationToken), query);

        long totalCount = await filtered.LongCountAsync(cancellationToken);
        List<BulkOrderItemViewShape> shapes = await filtered
            .OrderByDescending(x => x.BulkOrder.CreationTime)
            .ThenByDescending(x => x.Item.Id)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        List<BulkOrderItemViewModel> models = await FillDetailsAsync(shapes, cancellationToken);

        return new PagedResultDto<BulkOrderItemViewResponse>(totalCount, models.Select(x => x.View).ToList());
    }

    /// <summary>
    /// 按订单项Id集合查询销售Sku列表
    /// </summary>
    /// <param name="itemIds">批量订单项Id集合</param>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售Sku列表</returns>
    private async Task<List<BulkOrderItemSalesSkuInfoDto>> GetSkuListAsync(IReadOnlyCollection<long> itemIds, long bulkOrderId, CancellationToken cancellationToken)
    {
        if (itemIds.Count == 0)
        {
            return [];
        }

        List<long> ids = itemIds.Distinct().ToList();
        IQueryable<BulkOrderItemSalesSku> skuQueryable = await _bulkOrderItemSalesSkuRepository.GetQueryableAsync();
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();

        List<BulkOrderItemSalesSkuShape> shapes = await (
            from salesSku in skuQueryable
            where salesSku.BulkOrderItemId != null && ids.Contains(salesSku.BulkOrderItemId.Value)
            join item in itemQueryable on salesSku.BulkOrderItemId equals (long?)item.Id into itemGroup
            from item in itemGroup.DefaultIfEmpty()
            join salesSpu in salesSpuQueryable on salesSku.SalesSpuId equals salesSpu.Id into salesSpuGroup
            from salesSpu in salesSpuGroup.DefaultIfEmpty()
            orderby salesSku.Id
            select new BulkOrderItemSalesSkuShape
            {
                SalesSku = salesSku,
                BulkOrderItem = item,
                SalesSpu = salesSpu,
            })
            .ToListAsync(cancellationToken);

        Dictionary<long, double> pendingLookup = await BuildSkuPendingLookupAsync([bulkOrderId], cancellationToken);
        return shapes.Select(x => ToSalesSkuDto(x, pendingLookup.GetValueOrDefault(x.SalesSku.Id))).ToList();
    }

    /// <summary>
    /// 构建订单项视图查询(订单项 INNER JOIN 批量订单, 其余左连)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<BulkOrderItemViewShape>> BuildViewQueryableAsync(CancellationToken cancellationToken)
    {
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<BulkOrder> bulkOrderQueryable = await _bulkOrderRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Brand> brandQueryable = await _brandRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        return from item in itemQueryable
               join bulkOrder in bulkOrderQueryable on item.BulkOrderId equals bulkOrder.Id
               join store in storeQueryable on bulkOrder.StoreId equals store.Id into storeGroup
               from store in storeGroup.DefaultIfEmpty()
               join company in companyQueryable on bulkOrder.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               join salesSpu in salesSpuQueryable on item.SalesSpuId equals salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join customerSpu in customerSpuQueryable on (item.CustomerSpuId ?? 0L) equals customerSpu.Id into customerSpuGroup
               from customerSpu in customerSpuGroup.DefaultIfEmpty()
               join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join brand in brandQueryable on (spu == null ? 0L : spu.BrandId) equals brand.Id into brandGroup
               from brand in brandGroup.DefaultIfEmpty()
               join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouseQueryable on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               select new BulkOrderItemViewShape
               {
                   Item = item,
                   BulkOrder = bulkOrder,
                   Store = store,
                   Company = company,
                   SalesSpu = salesSpu,
                   CustomerSpu = customerSpu,
                   Spu = spu,
                   Brand = brand,
                   Supplier = supplier,
                   Warehouse = warehouse,
               };
    }

    /// <summary>
    /// 应用分页查询过滤条件
    /// </summary>
    /// <param name="queryable">查询</param>
    /// <param name="query">分页查询条件</param>
    /// <returns>过滤后的查询</returns>
    private static IQueryable<BulkOrderItemViewShape> ApplyFilter(IQueryable<BulkOrderItemViewShape> queryable, GetPageBulkOrderItemsQuery query)
    {
        if (query.Id != null)
        {
            queryable = queryable.Where(x => x.Item.Id == query.Id);
        }

        if (query.IsConfirm != null)
        {
            queryable = queryable.Where(x => x.Item.IsConfirm == query.IsConfirm);
        }

        if (!string.IsNullOrWhiteSpace(query.ProductType))
        {
            queryable = queryable.Where(x => x.BulkOrder.ProductType == query.ProductType);
        }

        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            queryable = queryable.Where(x => x.BulkOrder.Number.Contains(query.Number));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerOrderNumber))
        {
            queryable = queryable.Where(x => x.BulkOrder.CustomerOrderNumber.Contains(query.CustomerOrderNumber));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerPONumber))
        {
            queryable = queryable.Where(x => x.BulkOrder.CustomerPONumber != null && x.BulkOrder.CustomerPONumber.Contains(query.CustomerPONumber));
        }

        if (!string.IsNullOrWhiteSpace(query.OrderRef))
        {
            queryable = queryable.Where(x => x.BulkOrder.OrderRef != null && x.BulkOrder.OrderRef.Contains(query.OrderRef));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerSerialNumber))
        {
            queryable = queryable.Where(x => x.BulkOrder.CustomerSerialNumber != null && x.BulkOrder.CustomerSerialNumber.Contains(query.CustomerSerialNumber));
        }

        if (query.StoreId != null)
        {
            queryable = queryable.Where(x => x.BulkOrder.StoreId == query.StoreId);
        }

        if (query.CompanyId != null)
        {
            queryable = queryable.Where(x => x.BulkOrder.CompanyId == query.CompanyId);
        }

        if (!string.IsNullOrWhiteSpace(query.SalesSpuCode))
        {
            queryable = queryable.Where(x => x.Item.SalesSpuCode == query.SalesSpuCode);
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerSpuCode))
        {
            queryable = queryable.Where(x => x.Item.CustomerSpuCode != null && x.Item.CustomerSpuCode.Contains(query.CustomerSpuCode));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerSpuBagNumber))
        {
            queryable = queryable.Where(x => x.CustomerSpu != null && x.CustomerSpu.BagNumber != null && x.CustomerSpu.BagNumber.Contains(query.CustomerSpuBagNumber));
        }

        if (query.SpuId != null)
        {
            queryable = queryable.Where(x => x.Item.SpuId == query.SpuId);
        }

        if (query.SupplierId != null)
        {
            queryable = queryable.Where(x => x.Supplier != null && x.Supplier.Id == query.SupplierId);
        }

        if (query.WarehouseId != null)
        {
            queryable = queryable.Where(x => x.Item.WarehouseId == query.WarehouseId);
        }

        if (!string.IsNullOrWhiteSpace(query.CreatedByName))
        {
            queryable = queryable.Where(x => x.BulkOrder.Creator != null && x.BulkOrder.Creator.Contains(query.CreatedByName));
        }

        if (query.CreatedOnStart != null)
        {
            queryable = queryable.Where(x => x.BulkOrder.CreationTime >= query.CreatedOnStart);
        }

        if (query.CreatedOnEnd != null)
        {
            queryable = queryable.Where(x => x.BulkOrder.CreationTime <= query.CreatedOnEnd);
        }

        if (query.DeliveryOnStart != null)
        {
            queryable = queryable.Where(x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn >= query.DeliveryOnStart);
        }

        if (query.DeliveryOnEnd != null)
        {
            queryable = queryable.Where(x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn <= query.DeliveryOnEnd);
        }

        if (query.BulkOrderId != null)
        {
            queryable = queryable.Where(x => x.Item.BulkOrderId == query.BulkOrderId);
        }

        string canceledStatus = nameof(BulkOrderStatusEnum.Canceled);
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            queryable = queryable.Where(x => x.BulkOrder.Status == query.Status);
        }
        else
        {
            queryable = queryable.Where(x => x.BulkOrder.Status != canceledStatus);
        }

        return queryable;
    }

    /// <summary>
    /// 回填销售Sku与附件Id
    /// </summary>
    /// <param name="shapes">订单项视图行</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单项视图模型列表</returns>
    private async Task<List<BulkOrderItemViewModel>> FillDetailsAsync(List<BulkOrderItemViewShape> shapes, CancellationToken cancellationToken)
    {
        if (shapes.Count == 0)
        {
            return [];
        }

        List<long> itemIds = shapes.Select(x => x.Item.Id).ToList();
        List<long> bulkOrderIds = shapes.Select(x => x.Item.BulkOrderId).Distinct().ToList();

        Dictionary<(long, long), double> itemPendingLookup = await BuildItemPendingLookupAsync(bulkOrderIds, cancellationToken);

        IQueryable<BulkOrderItemSalesSku> skuQueryable = await _bulkOrderItemSalesSkuRepository.GetQueryableAsync();
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();

        List<BulkOrderItemSalesSkuShape> skuShapes = await (
            from salesSku in skuQueryable
            where salesSku.BulkOrderItemId != null && itemIds.Contains(salesSku.BulkOrderItemId.Value)
            join item in itemQueryable on salesSku.BulkOrderItemId equals (long?)item.Id into itemGroup
            from item in itemGroup.DefaultIfEmpty()
            join salesSpu in salesSpuQueryable on salesSku.SalesSpuId equals salesSpu.Id into salesSpuGroup
            from salesSpu in salesSpuGroup.DefaultIfEmpty()
            orderby salesSku.Id
            select new BulkOrderItemSalesSkuShape
            {
                SalesSku = salesSku,
                BulkOrderItem = item,
                SalesSpu = salesSpu,
            })
            .ToListAsync(cancellationToken);

        Dictionary<long, double> skuPendingLookup = await BuildSkuPendingLookupAsync(bulkOrderIds, cancellationToken);
        List<BulkOrderItemSalesSkuInfoDto> skuList = skuShapes.Select(x => ToSalesSkuDto(x, skuPendingLookup.GetValueOrDefault(x.SalesSku.Id))).ToList();
        ILookup<long?, BulkOrderItemSalesSkuInfoDto> skuLookup = skuList.ToLookup(x => x.BulkOrderItemId);

        IQueryable<Attachment> attachmentQueryable = await _attachmentRepository.GetQueryableAsync();
        string ownerType = nameof(AttachmentOwnerTypeEnum.BulkOrderItem);
        List<Attachment> attachments = await attachmentQueryable
            .Where(x => x.OwnerType == ownerType && x.OwnerId != null && itemIds.Contains(x.OwnerId.Value))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
        ILookup<long, long> attachmentLookup = attachments.ToLookup(x => x.OwnerId!.Value, x => x.Id);

        List<BulkOrderItemViewModel> models = [];
        foreach (BulkOrderItemViewShape shape in shapes)
        {
            double pending = itemPendingLookup.GetValueOrDefault((shape.Item.Id, shape.Item.SalesSpuId));
            BulkOrderItemViewResponse view = ToViewDto(shape, pending);
            view.SkuInfos = skuLookup[shape.Item.Id].ToList();
            view.AttachmentIds = attachmentLookup[shape.Item.Id].ToList();
            models.Add(new BulkOrderItemViewModel(view));
        }

        return models;
    }

    /// <summary>
    /// 构建订单项维度的待出库数量(键: 订单项Id + 销售产品Id)
    /// </summary>
    /// <param name="bulkOrderIds">批量订单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>字典</returns>
    private async Task<Dictionary<(long, long), double>> BuildItemPendingLookupAsync(IReadOnlyCollection<long> bulkOrderIds, CancellationToken cancellationToken)
    {
        List<PendingRow> rows = await BuildPendingRowsAsync(bulkOrderIds, cancellationToken);
        Dictionary<(long, long), double> lookup = [];
        foreach (PendingRow row in rows)
        {
            if (row.RelationItemId == null || row.SalesSpuId == null)
            {
                continue;
            }

            (long, long) key = (row.RelationItemId.Value, row.SalesSpuId.Value);
            lookup[key] = lookup.GetValueOrDefault(key) + row.Qty;
        }

        return lookup;
    }

    /// <summary>
    /// 构建销售Sku维度的待出库数量(键: 销售Sku行Id)
    /// </summary>
    /// <param name="bulkOrderIds">批量订单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>字典</returns>
    private async Task<Dictionary<long, double>> BuildSkuPendingLookupAsync(IReadOnlyCollection<long> bulkOrderIds, CancellationToken cancellationToken)
    {
        List<PendingRow> rows = await BuildPendingRowsAsync(bulkOrderIds, cancellationToken);
        Dictionary<long, double> lookup = [];
        foreach (PendingRow row in rows)
        {
            lookup[row.RelationSkuId] = lookup.GetValueOrDefault(row.RelationSkuId) + row.Qty;
        }

        return lookup;
    }

    /// <summary>
    /// 查询待出库的批次项数据
    /// </summary>
    /// <param name="bulkOrderIds">批量订单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>待出库数据</returns>
    private async Task<List<PendingRow>> BuildPendingRowsAsync(IReadOnlyCollection<long> bulkOrderIds, CancellationToken cancellationToken)
    {
        if (bulkOrderIds.Count == 0)
        {
            return [];
        }

        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatchItem> itemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();
        string pendingStatus = nameof(LeaveStockBatchStatusEnum.Pending);
        string relationType = nameof(BusinessOrderTypeEnum.BulkOrder);
        List<long> ids = bulkOrderIds.Distinct().ToList();

        return await (
            from batch in batchQueryable
            where batch.Status == pendingStatus && batch.RelationType == relationType && ids.Contains(batch.RelationId)
            join item in itemQueryable on batch.Id equals item.LeaveStockBatchId!.Value
            select new PendingRow(batch.RelationId, batch.RelationItemId, item.SalesSpuId, item.RelationItemId, item.Qty))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 视图行转 DTO
    /// </summary>
    /// <param name="shape">视图行</param>
    /// <param name="pendingLeaveStockQty">待出库数量</param>
    /// <returns>批量订单项视图</returns>
    private static BulkOrderItemViewResponse ToViewDto(BulkOrderItemViewShape shape, double pendingLeaveStockQty)
    {
        BulkOrderItem item = shape.Item;
        BulkOrder bulkOrder = shape.BulkOrder;
        string? packetInfo = string.IsNullOrWhiteSpace(item.PacketInfo) ? shape.SalesSpu?.BulkOrderPacketInfo : item.PacketInfo;

        return new BulkOrderItemViewResponse
        {
            Id = item.Id,
            IsAssign = Math.Abs(item.DeductQty + item.CustomizedQty - item.Qty) < AssignEpsilon,
            IsConfirm = item.IsConfirm,
            BulkOrderId = item.BulkOrderId,
            SalesSpuId = item.SalesSpuId,
            SalesSpuCode = item.SalesSpuCode,
            SalesSpuName = shape.SalesSpu?.Name ?? string.Empty,
            SalesSpuDescription = shape.SalesSpu?.Description,
            CustomerSpuId = item.CustomerSpuId,
            CustomerSpuCode = item.CustomerSpuCode,
            CustomerSpuBagNumber = shape.CustomerSpu?.BagNumber,
            BrandId = shape.Spu?.BrandId,
            BrandCode = shape.Brand?.Code,
            BrandName = shape.Brand?.Name,
            SpuId = item.SpuId,
            SpuCode = shape.Spu?.Code ?? string.Empty,
            SpuName = shape.Spu?.Name ?? string.Empty,
            SupplierId = shape.Spu?.SupplierId ?? 0L,
            SupplierCode = shape.Supplier?.Code ?? string.Empty,
            WarehouseId = item.WarehouseId,
            WarehouseCode = shape.Warehouse?.Code ?? string.Empty,
            Qty = item.Qty,
            DeductQty = item.DeductQty,
            CustomizedQty = item.CustomizedQty,
            LeaveStockQty = item.LeaveStockQty,
            PendingLeaveStockQty = pendingLeaveStockQty,
            PacketInfo = packetInfo,
            Remark = item.Remark,
            ProductType = bulkOrder.ProductType,
            Number = bulkOrder.Number,
            CustomerOrderNumber = bulkOrder.CustomerOrderNumber,
            CustomerPONumber = bulkOrder.CustomerPONumber,
            OrderRef = bulkOrder.OrderRef,
            CustomerSerialNumber = bulkOrder.CustomerSerialNumber,
            StoreId = bulkOrder.StoreId,
            StoreCode = shape.Store?.Code ?? string.Empty,
            StoreName = shape.Store?.Name ?? string.Empty,
            CompanyId = bulkOrder.CompanyId,
            CompanyCode = shape.Company?.Code ?? string.Empty,
            CompanyName = shape.Company?.Name ?? string.Empty,
            TransportWay = bulkOrder.TransportWay,
            DeliveryOn = bulkOrder.DeliveryOn,
            FinishedTime = bulkOrder.FinishedTime,
            Status = bulkOrder.Status,
            BulkOrderRemark = bulkOrder.Remark,
        };
    }

    /// <summary>
    /// 销售Sku行转 DTO
    /// </summary>
    /// <param name="shape">销售Sku行</param>
    /// <param name="pendingLeaveStockQty">待出库数量</param>
    /// <returns>销售Sku信息</returns>
    private static BulkOrderItemSalesSkuInfoDto ToSalesSkuDto(BulkOrderItemSalesSkuShape shape, double pendingLeaveStockQty)
    {
        BulkOrderItemSalesSku salesSku = shape.SalesSku;
        return new BulkOrderItemSalesSkuInfoDto
        {
            Id = salesSku.Id,
            BulkOrderId = shape.BulkOrderItem?.BulkOrderId ?? 0L,
            BulkOrderItemId = salesSku.BulkOrderItemId,
            SalesSkuId = salesSku.SalesSkuId,
            SalesSpuId = salesSku.SalesSpuId,
            SalesSpuCode = shape.SalesSpu?.Code,
            SalesSpuName = shape.SalesSpu?.Name,
            SalesSpuDescription = shape.SalesSpu?.Description,
            Qty = salesSku.Qty,
            DeductQty = salesSku.DeductQty,
            CustomizedQty = salesSku.CustomizedQty,
            LeaveStockQty = salesSku.LeaveStockQty,
            OweQty = salesSku.Qty - salesSku.LeaveStockQty,
            PendingLeaveStockQty = pendingLeaveStockQty,
            SkuAttributes = salesSku.SkuAttributes,
            OtherAttributes = salesSku.OtherAttributes,
        };
    }

    /// <summary>
    /// 待出库批次项数据
    /// </summary>
    /// <param name="RelationId">批量订单Id</param>
    /// <param name="RelationItemId">批量订单项Id(可空)</param>
    /// <param name="SalesSpuId">销售产品Id(可空)</param>
    /// <param name="RelationSkuId">销售Sku行Id</param>
    /// <param name="Qty">数量</param>
    private sealed record PendingRow(long RelationId, long? RelationItemId, long? SalesSpuId, long RelationSkuId, double Qty);

    /// <summary>
    /// 订单项视图模型(内部包装)
    /// </summary>
    /// <param name="View">视图</param>
    private sealed record BulkOrderItemViewModel(BulkOrderItemViewResponse View);
}
