using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.AuditLogs.Queries;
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
using Snow.Exceptions;

namespace MXERP.Infrastructure.BulkOrders;

/// <summary>
/// 批量订单查询服务实现: 对齐 Java 侧 BulkOrderQueryServiceImpl + BulkOrderQueryMapper.xml / BulkOrderItemQueryMapper.xml / BulkOrderItemSalesSkuQueryMapper.xml
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class BulkOrderQueryService : IBulkOrderQueryService
{
    /// <summary>
    /// 分组过滤时排除的公司Id(与 Java mapper 一致)
    /// </summary>
    private const long GroupExcludedCompanyId = 349;

    /// <summary>
    /// 其它分组标识(与 Java mapper 一致)
    /// </summary>
    private const string OtherGroup = "Other";

    /// <summary>
    /// 分配判定容差(与 Java mapper 的 0.000000001 一致)
    /// </summary>
    private const double AssignEpsilon = 0.000000001;

    private readonly IReadOnlyRepository<BulkOrder> _bulkOrderRepository;
    private readonly IReadOnlyRepository<BulkOrderItem> _bulkOrderItemRepository;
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
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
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
    /// <param name="auditLogQueryService">操作日志查询服务</param>
    public BulkOrderQueryService(
        IReadOnlyRepository<BulkOrder> bulkOrderRepository,
        IReadOnlyRepository<BulkOrderItem> bulkOrderItemRepository,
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
        IReadOnlyRepository<Attachment> attachmentRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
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
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderRow> orderQueryable = await BuildOrderQueryableAsync(cancellationToken);
        BulkOrderRow? row = await orderQueryable.FirstOrDefaultAsync(x => x.BulkOrder.Id == id, cancellationToken);
        if (row is null)
        {
            throw new UserFriendlyException("批量订单不存在!");
        }

        BulkOrderDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> FindByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderRow> orderQueryable = await BuildOrderQueryableAsync(cancellationToken);
        BulkOrderRow? row = await orderQueryable.FirstOrDefaultAsync(x => x.BulkOrder.Id == id, cancellationToken);
        if (row is null)
        {
            return null;
        }

        BulkOrderDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> GetByIdOrNumberAsync(GetBulkOrderByIdOrNumberQuery query, CancellationToken cancellationToken = default)
    {
        bool hasId = query.Id.HasValue && query.Id.Value > 0;
        bool hasNumber = !string.IsNullOrWhiteSpace(query.Number);
        if (!hasId && !hasNumber)
        {
            return null;
        }

        long id = query.Id ?? 0L;
        string number = query.Number ?? string.Empty;
        IQueryable<BulkOrderRow> orderQueryable = await BuildOrderQueryableAsync(cancellationToken);
        IQueryable<BulkOrderRow> filtered = orderQueryable;
        if (hasId && hasNumber)
        {
            filtered = filtered.Where(x => x.BulkOrder.Id == id || x.BulkOrder.Number == number);
        }
        else if (hasId)
        {
            filtered = filtered.Where(x => x.BulkOrder.Id == id);
        }
        else
        {
            filtered = filtered.Where(x => x.BulkOrder.Number == number);
        }

        BulkOrderRow? row = await filtered.FirstOrDefaultAsync(cancellationToken);
        if (row is null)
        {
            return null;
        }

        BulkOrderDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<BulkOrderDto>> GetPageAsync(GetPageBulkOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderRow> orderQueryable = await BuildOrderQueryableAsync(cancellationToken);
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();

        IQueryable<BulkOrderRow> filtered = orderQueryable;

        if (!string.IsNullOrWhiteSpace(query.ProductType))
        {
            string productType = query.ProductType;
            filtered = filtered.Where(x => x.BulkOrder.ProductType == productType);
        }

        if (!string.IsNullOrWhiteSpace(query.Group))
        {
            string group = query.Group;
            filtered = filtered.Where(x => x.BulkOrder.CompanyId != GroupExcludedCompanyId);
            filtered = group == OtherGroup
                ? filtered.Where(x => x.Company != null && x.Company.Group != "Overseas" && x.Company.Group != "Sea")
                : filtered.Where(x => x.Company != null && x.Company.Group == group);
        }

        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            string number = query.Number;
            filtered = filtered.Where(x => x.BulkOrder.Number.Contains(number));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerOrderNumber))
        {
            string customerOrderNumber = query.CustomerOrderNumber;
            filtered = filtered.Where(x => x.BulkOrder.CustomerOrderNumber.Contains(customerOrderNumber));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerPONumber))
        {
            string customerPONumber = query.CustomerPONumber;
            filtered = filtered.Where(x => x.BulkOrder.CustomerPONumber != null && x.BulkOrder.CustomerPONumber.Contains(customerPONumber));
        }

        if (!string.IsNullOrWhiteSpace(query.OrderRef))
        {
            string orderRef = query.OrderRef;
            filtered = filtered.Where(x => x.BulkOrder.OrderRef != null && x.BulkOrder.OrderRef.Contains(orderRef));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerSerialNumber))
        {
            string customerSerialNumber = query.CustomerSerialNumber;
            filtered = filtered.Where(x => x.BulkOrder.CustomerSerialNumber != null && x.BulkOrder.CustomerSerialNumber.Contains(customerSerialNumber));
        }

        if (!string.IsNullOrWhiteSpace(query.CreatedByName))
        {
            string createdByName = query.CreatedByName;
            filtered = filtered.Where(x => x.BulkOrder.Creator != null && x.BulkOrder.Creator.Contains(createdByName));
        }

        if (query.CreatedOnStart.HasValue)
        {
            DateTime createdOnStart = query.CreatedOnStart.Value;
            filtered = filtered.Where(x => x.BulkOrder.CreationTime >= createdOnStart);
        }

        if (query.CreatedOnEnd.HasValue)
        {
            DateTime createdOnEnd = query.CreatedOnEnd.Value;
            filtered = filtered.Where(x => x.BulkOrder.CreationTime <= createdOnEnd);
        }

        if (query.DeliveryOnStart.HasValue)
        {
            DateTime deliveryOnStart = query.DeliveryOnStart.Value;
            filtered = filtered.Where(x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn >= deliveryOnStart);
        }

        if (query.DeliveryOnEnd.HasValue)
        {
            DateTime deliveryOnEnd = query.DeliveryOnEnd.Value;
            filtered = filtered.Where(x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn <= deliveryOnEnd);
        }

        if (query.StoreId.HasValue && query.StoreId.Value > 0)
        {
            long storeId = query.StoreId.Value;
            filtered = filtered.Where(x => x.BulkOrder.StoreId == storeId);
        }

        if (query.CompanyId.HasValue && query.CompanyId.Value > 0)
        {
            long companyId = query.CompanyId.Value;
            filtered = filtered.Where(x => x.BulkOrder.CompanyId == companyId);
        }

        if (query.IsConfirm.HasValue)
        {
            bool isConfirm = query.IsConfirm.Value;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.IsConfirm == isConfirm));
        }

        if (!string.IsNullOrWhiteSpace(query.SalesSpuCode))
        {
            string salesSpuCode = query.SalesSpuCode;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.SalesSpuCode == salesSpuCode));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerSpuCode))
        {
            string customerSpuCode = query.CustomerSpuCode;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id
                && item.CustomerSpuCode != null
                && item.CustomerSpuCode.Contains(customerSpuCode)));
        }

        if (!string.IsNullOrWhiteSpace(query.CustomerSpuBagNumber))
        {
            string customerSpuBagNumber = query.CustomerSpuBagNumber;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id
                && item.CustomerSpuId != null
                && customerSpuQueryable.Any(customerSpu => customerSpu.Id == item.CustomerSpuId.Value
                    && customerSpu.BagNumber != null
                    && customerSpu.BagNumber.Contains(customerSpuBagNumber))));
        }

        if (query.SpuId.HasValue && query.SpuId.Value > 0)
        {
            long spuId = query.SpuId.Value;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.SpuId == spuId));
        }

        if (query.SupplierId.HasValue && query.SupplierId.Value > 0)
        {
            long supplierId = query.SupplierId.Value;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id
                && spuQueryable.Any(spu => spu.Id == item.SpuId && spu.SupplierId == supplierId)));
        }

        if (query.WarehouseId.HasValue && query.WarehouseId.Value > 0)
        {
            long warehouseId = query.WarehouseId.Value;
            filtered = filtered.Where(x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.WarehouseId == warehouseId));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            string status = query.Status;
            filtered = filtered.Where(x => x.BulkOrder.Status == status);
        }
        else
        {
            string canceled = nameof(BulkOrderStatusEnum.Canceled);
            filtered = filtered.Where(x => x.BulkOrder.Status != canceled);
        }

        int totalCount = (int)await filtered.LongCountAsync(cancellationToken);
        List<BulkOrderRow> rows = await filtered
            .OrderByDescending(x => x.BulkOrder.CreationTime)
            .ThenByDescending(x => x.BulkOrder.Id)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<BulkOrderDto> list = rows.Select(ToDto).ToList();
        await FillPendingAsync(list, cancellationToken);
        return new PagedResultDto<BulkOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemDto>> GetItemListAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderItemJoinShape> itemQueryable = await BuildItemQueryableAsync([bulkOrderId], cancellationToken);
        List<BulkOrderItemJoinShape> shapes = await itemQueryable.ToListAsync(cancellationToken);

        Dictionary<(long, long), double> pendingLookup = await BuildItemPendingLookupAsync([bulkOrderId], cancellationToken);
        List<BulkOrderItemDto> list = shapes.Select(x => ToItemDto(x, GetItemPendingQty(pendingLookup, x.Item.Id, x.Item.SalesSpuId))).ToList();
        await FillItemDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetSalesSkuListAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderItemSalesSkuJoinShape> skuQueryable = await BuildSalesSkuQueryableAsync(bulkOrderId, cancellationToken);
        List<BulkOrderItemSalesSkuJoinShape> shapes = await skuQueryable.ToListAsync(cancellationToken);

        Dictionary<long, double> pendingLookup = await BuildSkuPendingLookupAsync([bulkOrderId], cancellationToken);
        return shapes.Select(x => ToSalesSkuDto(x, pendingLookup.GetValueOrDefault(x.SalesSku.Id))).ToList();
    }

    /// <summary>
    /// 批量订单主体查询(左连门店与公司)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<BulkOrderRow>> BuildOrderQueryableAsync(CancellationToken cancellationToken)
    {
        IQueryable<BulkOrder> orderQueryable = await _bulkOrderRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();

        return from bulkOrder in orderQueryable
               join store in storeQueryable on bulkOrder.StoreId equals store.Id into storeGroup
               from store in storeGroup.DefaultIfEmpty()
               join company in companyQueryable on bulkOrder.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               select new BulkOrderRow
               {
                   BulkOrder = bulkOrder,
                   Store = store,
                   Company = company,
               };
    }

    /// <summary>
    /// 批量订单项查询(左连销售产品/客人产品/产品/品牌/供应商/仓库)
    /// </summary>
    /// <param name="bulkOrderIds">批量订单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<BulkOrderItemJoinShape>> BuildItemQueryableAsync(IReadOnlyCollection<long> bulkOrderIds, CancellationToken cancellationToken)
    {
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Brand> brandQueryable = await _brandRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        return from item in itemQueryable
               where bulkOrderIds.Contains(item.BulkOrderId)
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
               orderby item.Id
               select new BulkOrderItemJoinShape
               {
                   Item = item,
                   SalesSpu = salesSpu,
                   CustomerSpu = customerSpu,
                   Spu = spu,
                   Brand = brand,
                   Supplier = supplier,
                   Warehouse = warehouse,
               };
    }

    /// <summary>
    /// 批量订单项销售Sku查询(左连批量订单项与销售产品)
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<BulkOrderItemSalesSkuJoinShape>> BuildSalesSkuQueryableAsync(long bulkOrderId, CancellationToken cancellationToken)
    {
        IQueryable<BulkOrderItemSalesSku> skuQueryable = await _bulkOrderItemSalesSkuRepository.GetQueryableAsync();
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();

        return from salesSku in skuQueryable
               join item in itemQueryable on salesSku.BulkOrderItemId equals (long?)item.Id into itemGroup
               from item in itemGroup.DefaultIfEmpty()
               where item != null && item.BulkOrderId == bulkOrderId
               join salesSpu in salesSpuQueryable on salesSku.SalesSpuId equals salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               orderby salesSku.Id
               select new BulkOrderItemSalesSkuJoinShape
               {
                   SalesSku = salesSku,
                   BulkOrderItem = item,
                   SalesSpu = salesSpu,
               };
    }

    /// <summary>
    /// 回填订单项与操作日志
    /// </summary>
    /// <param name="list">批量订单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    private async Task FillDetailsAsync(List<BulkOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<BulkOrderItemJoinShape> itemQueryable = await BuildItemQueryableAsync(ids, cancellationToken);
        List<BulkOrderItemJoinShape> shapes = await itemQueryable.ToListAsync(cancellationToken);

        Dictionary<(long, long), double> pendingLookup = await BuildItemPendingLookupAsync(ids, cancellationToken);
        List<BulkOrderItemDto> itemList = shapes
            .Select(x => ToItemDto(x, GetItemPendingQty(pendingLookup, x.Item.Id, x.Item.SalesSpuId)))
            .ToList();
        await FillItemDetailsAsync(itemList, cancellationToken);
        ILookup<long, BulkOrderItemDto> itemLookup = itemList.ToLookup(x => x.BulkOrderId);

        await FillPendingAsync(list, cancellationToken);

        foreach (BulkOrderDto dto in list)
        {
            dto.BulkOrderItems = itemLookup[dto.Id].ToList();
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(BulkOrder), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 回填订单项的销售Sku与附件Id
    /// </summary>
    /// <param name="list">订单项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    private async Task FillItemDetailsAsync(List<BulkOrderItemDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> itemIds = list.Select(x => x.Id).ToList();

        IQueryable<BulkOrderItemSalesSku> skuQueryable = await _bulkOrderItemSalesSkuRepository.GetQueryableAsync();
        IQueryable<BulkOrderItem> itemQueryable = await _bulkOrderItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();

        IQueryable<BulkOrderItemSalesSkuJoinShape> skuJoinQueryable =
            from salesSku in skuQueryable
            where salesSku.BulkOrderItemId != null && itemIds.Contains(salesSku.BulkOrderItemId.Value)
            join item in itemQueryable on salesSku.BulkOrderItemId equals (long?)item.Id into itemGroup
            from item in itemGroup.DefaultIfEmpty()
            join salesSpu in salesSpuQueryable on salesSku.SalesSpuId equals salesSpu.Id into salesSpuGroup
            from salesSpu in salesSpuGroup.DefaultIfEmpty()
            orderby salesSku.Id
            select new BulkOrderItemSalesSkuJoinShape
            {
                SalesSku = salesSku,
                BulkOrderItem = item,
                SalesSpu = salesSpu,
            };

        List<BulkOrderItemSalesSkuJoinShape> skuShapes = await skuJoinQueryable.ToListAsync(cancellationToken);
        List<long> bulkOrderIds = list.Select(x => x.BulkOrderId).Distinct().ToList();
        Dictionary<long, double> skuPendingLookup = await BuildSkuPendingLookupAsync(bulkOrderIds, cancellationToken);
        List<BulkOrderItemSalesSkuInfoDto> skuList = skuShapes
            .Select(x => ToSalesSkuDto(x, skuPendingLookup.GetValueOrDefault(x.SalesSku.Id)))
            .ToList();
        ILookup<long?, BulkOrderItemSalesSkuInfoDto> skuLookup = skuList.ToLookup(x => x.BulkOrderItemId);

        IQueryable<Attachment> attachmentQueryable = await _attachmentRepository.GetQueryableAsync();
        string ownerType = nameof(AttachmentOwnerTypeEnum.BulkOrderItem);
        List<Attachment> attachments = await attachmentQueryable
            .Where(x => x.OwnerType == ownerType && x.OwnerId != null && itemIds.Contains(x.OwnerId.Value))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
        ILookup<long, long> attachmentLookup = attachments.ToLookup(x => x.OwnerId!.Value, x => x.Id);

        foreach (BulkOrderItemDto dto in list)
        {
            dto.SkuInfos = skuLookup[dto.Id].ToList();
            dto.AttachmentIds = attachmentLookup[dto.Id].ToList();
        }
    }

    /// <summary>
    /// 回填批量订单的待出库数量
    /// </summary>
    /// <param name="list">批量订单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    private async Task FillPendingAsync(List<BulkOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatchItem> itemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();
        string pendingStatus = nameof(LeaveStockBatchStatusEnum.Pending);
        string relationType = nameof(BusinessOrderTypeEnum.BulkOrder);

        List<PendingRow> rows = await (
            from batch in batchQueryable
            where batch.Status == pendingStatus && batch.RelationType == relationType && ids.Contains(batch.RelationId)
            join item in itemQueryable on batch.Id equals item.LeaveStockBatchId!.Value
            select new PendingRow(batch.RelationId, batch.RelationItemId, item.SalesSpuId, item.RelationItemId, item.Qty))
            .ToListAsync(cancellationToken);

        Dictionary<long, double> orderLookup = rows
            .GroupBy(x => x.RelationId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty));

        foreach (BulkOrderDto dto in list)
        {
            dto.PendingLeaveStockQty = orderLookup.GetValueOrDefault(dto.Id);
        }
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
    /// 取订单项的待出库数量
    /// </summary>
    /// <param name="lookup">待出库字典</param>
    /// <param name="bulkOrderItemId">批量订单项Id</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <returns>待出库数量</returns>
    private static double GetItemPendingQty(Dictionary<(long, long), double> lookup, long bulkOrderItemId, long salesSpuId)
    {
        return lookup.GetValueOrDefault((bulkOrderItemId, salesSpuId));
    }

    /// <summary>
    /// 主体行转 DTO
    /// </summary>
    /// <param name="row">主体行</param>
    /// <returns>批量订单</returns>
    private static BulkOrderDto ToDto(BulkOrderRow row)
    {
        BulkOrder order = row.BulkOrder;
        double oweQty = order.Qty - order.LeaveStockQty;
        return new BulkOrderDto
        {
            Id = order.Id,
            ProductType = order.ProductType,
            IsAssign = Math.Abs(order.DeductQty + order.CustomizedQty - order.Qty) < AssignEpsilon,
            Number = order.Number,
            CustomerOrderNumber = order.CustomerOrderNumber,
            CustomerPONumber = order.CustomerPONumber,
            OrderRef = order.OrderRef,
            CustomerSerialNumber = order.CustomerSerialNumber,
            StoreId = order.StoreId,
            StoreCode = row.Store?.Code,
            StoreName = row.Store?.Name,
            CompanyId = order.CompanyId,
            CompanyCode = row.Company?.Code,
            CompanyName = row.Company?.Name,
            TransportWay = order.TransportWay,
            DeliveryOn = order.DeliveryOn,
            Qty = order.Qty,
            DeductQty = order.DeductQty,
            CustomizedQty = order.CustomizedQty,
            LeaveStockQty = order.LeaveStockQty,
            OweQty = oweQty,
            Status = order.Status,
            PasserId = order.PasserId,
            Passer = order.Passer,
            PassedTime = order.PassedTime,
            FinisherId = order.FinisherId,
            Finisher = order.Finisher,
            FinishedTime = order.FinishedTime,
            CancelerId = order.CancelerId,
            Canceler = order.Canceler,
            CanceledTime = order.CanceledTime,
            Remark = order.Remark,
            CreatorId = order.CreatorId,
            Creator = order.Creator,
            CreationTime = order.CreationTime,
            LastModifierId = order.LastModifierId,
            LastModifier = order.LastModifier,
            LastModificationTime = order.LastModificationTime,
        };
    }

    /// <summary>
    /// 订单项行转 DTO
    /// </summary>
    /// <param name="shape">订单项行</param>
    /// <param name="pendingLeaveStockQty">待出库数量</param>
    /// <returns>订单项</returns>
    private static BulkOrderItemDto ToItemDto(BulkOrderItemJoinShape shape, double pendingLeaveStockQty)
    {
        BulkOrderItem item = shape.Item;
        string? packetInfo = string.IsNullOrWhiteSpace(item.PacketInfo) ? shape.SalesSpu?.BulkOrderPacketInfo : item.PacketInfo;
        return new BulkOrderItemDto
        {
            Id = item.Id,
            IsAssign = Math.Abs(item.DeductQty + item.CustomizedQty - item.Qty) < AssignEpsilon,
            IsConfirm = item.IsConfirm,
            BulkOrderId = item.BulkOrderId,
            SalesSpuId = item.SalesSpuId,
            SalesSpuCode = item.SalesSpuCode,
            SalesSpuName = shape.SalesSpu?.Name,
            SalesSpuDescription = shape.SalesSpu?.Description,
            CustomerSpuId = item.CustomerSpuId,
            CustomerSpuCode = item.CustomerSpuCode,
            CustomerSpuBagNumber = shape.CustomerSpu?.BagNumber,
            BrandId = shape.Spu?.BrandId,
            BrandCode = shape.Brand?.Code,
            BrandName = shape.Brand?.Name,
            SpuId = item.SpuId,
            SpuCode = shape.Spu?.Code,
            SpuName = shape.Spu?.Name,
            SupplierId = shape.Spu?.SupplierId,
            SupplierCode = shape.Supplier?.Code,
            WarehouseId = item.WarehouseId,
            WarehouseCode = shape.Warehouse?.Code,
            Qty = item.Qty,
            DeductQty = item.DeductQty,
            CustomizedQty = item.CustomizedQty,
            LeaveStockQty = item.LeaveStockQty,
            OweQty = item.Qty - item.LeaveStockQty,
            PendingLeaveStockQty = pendingLeaveStockQty,
            PacketInfo = packetInfo,
            Remark = item.Remark,
        };
    }

    /// <summary>
    /// 销售Sku行转 DTO
    /// </summary>
    /// <param name="shape">销售Sku行</param>
    /// <param name="pendingLeaveStockQty">待出库数量</param>
    /// <returns>销售Sku信息</returns>
    private static BulkOrderItemSalesSkuInfoDto ToSalesSkuDto(BulkOrderItemSalesSkuJoinShape shape, double pendingLeaveStockQty)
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
}
