using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Currencies;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveWarehouseOrders;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;
using System.Globalization;

namespace MXERP.Infrastructure.LeaveWarehouseOrders;

/// <summary>
/// 出仓单查询服务
/// </summary>
/// <remarks>
/// 与 Java 侧 LeaveWarehouseOrderQueryServiceImpl + LeaveWarehouseOrderQueryMapper.xml 对齐:
/// 出仓单项的关联类型/关联号来自出库批次, 币种来自公司 -> 币种, 均在查询侧连接得到。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class LeaveWarehouseOrderQueryService : ILeaveWarehouseOrderQueryService
{
    private readonly IReadOnlyRepository<LeaveWarehouseOrder> _leaveWarehouseOrderRepository;
    private readonly IReadOnlyRepository<LeaveWarehouseOrderItem> _leaveWarehouseOrderItemRepository;
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatchRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<Currency> _currencyRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveWarehouseOrderRepository">出仓单仓储</param>
    /// <param name="leaveWarehouseOrderItemRepository">出仓单项仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="currencyRepository">币种仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public LeaveWarehouseOrderQueryService(
        IReadOnlyRepository<LeaveWarehouseOrder> leaveWarehouseOrderRepository,
        IReadOnlyRepository<LeaveWarehouseOrderItem> leaveWarehouseOrderItemRepository,
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatchRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<Currency> currencyRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _leaveWarehouseOrderRepository = leaveWarehouseOrderRepository;
        _leaveWarehouseOrderItemRepository = leaveWarehouseOrderItemRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _spuRepository = spuRepository;
        _salesSpuRepository = salesSpuRepository;
        _companyRepository = companyRepository;
        _currencyRepository = currencyRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <summary>
    /// 按Id获取出仓单(含明细)
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单</returns>
    public async Task<LeaveWarehouseOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveWarehouseOrder> queryable = await _leaveWarehouseOrderRepository.GetQueryableAsync();
        LeaveWarehouseOrderDto? dto = await queryable
            .Where(x => x.Id == id)
            .ProjectToType<LeaveWarehouseOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (dto is null)
        {
            return null;
        }
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <summary>
    /// 按Id列表获取出仓单(含明细)
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单列表</returns>
    public async Task<List<LeaveWarehouseOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }
        IQueryable<LeaveWarehouseOrder> queryable = await _leaveWarehouseOrderRepository.GetQueryableAsync();
        List<LeaveWarehouseOrderDto> list = await queryable
            .Where(x => idList.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<LeaveWarehouseOrderDto>()
            .ToListAsync(cancellationToken);
        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <summary>
    /// 获取出仓单项列表
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单项列表</returns>
    public async Task<List<LeaveWarehouseOrderItemDto>> GetItemListAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveWarehouseOrderItemJoinShape> itemQueryable = await BuildItemQueryableAsync([id]);
        return await itemQueryable.ProjectToType<LeaveWarehouseOrderItemDto>().ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 分页查询出仓单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<PagedResultDto<LeaveWarehouseOrderDto>> GetPageAsync(GetPageLeaveWarehouseOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveWarehouseOrder> queryable = await _leaveWarehouseOrderRepository.GetQueryableAsync();

        if (!string.IsNullOrWhiteSpace(query.ProductType))
        {
            queryable = queryable.Where(x => x.ProductType == query.ProductType);
        }
        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            queryable = queryable.Where(x => x.Type == query.Type);
        }
        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            queryable = queryable.Where(x => x.Number.Contains(query.Number));
        }
        if (query.CompanyId is not null)
        {
            queryable = queryable.Where(x => x.CompanyId == query.CompanyId.Value);
        }
        if (!string.IsNullOrWhiteSpace(query.CreatedByName))
        {
            queryable = queryable.Where(x => x.Creator.Contains(query.CreatedByName));
        }
        if (query.CreatedOnStart is not null)
        {
            queryable = queryable.Where(x => x.CreationTime >= query.CreatedOnStart.Value);
        }
        if (query.CreatedOnEnd is not null)
        {
            queryable = queryable.Where(x => x.CreationTime <= query.CreatedOnEnd.Value);
        }
        if (query.IsPrinted is not null)
        {
            queryable = queryable.Where(x => x.IsPrinted == query.IsPrinted.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.LeaveStockBatchNumber)
            || !string.IsNullOrWhiteSpace(query.RelationType)
            || !string.IsNullOrWhiteSpace(query.RelationNumber)
            || !string.IsNullOrWhiteSpace(query.RelationCustomerOrderNumber)
            || !string.IsNullOrWhiteSpace(query.RelationCustomerPONumber))
        {
            IQueryable<LeaveWarehouseOrderItem> itemQueryable = await _leaveWarehouseOrderItemRepository.GetQueryableAsync();
            IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();

            if (!string.IsNullOrWhiteSpace(query.LeaveStockBatchNumber))
            {
                IQueryable<long?> matched = itemQueryable
                    .Where(x => x.LeaveWarehouseOrderId != null && x.LeaveStockBatchNumber.Contains(query.LeaveStockBatchNumber))
                    .Select(x => x.LeaveWarehouseOrderId);
                queryable = queryable.Where(x => matched.Contains(x.Id));
            }

            var relationMatched =
                from item in itemQueryable
                join batch in batchQueryable on item.LeaveStockBatchId equals batch.Id
                where item.LeaveWarehouseOrderId != null
                select new { item.LeaveWarehouseOrderId, batch.RelationType, batch.RelationNumber, batch.RelationCustomerOrderNumber, batch.RelationCustomerPONumber };

            if (!string.IsNullOrWhiteSpace(query.RelationType))
            {
                IQueryable<long?> matched = relationMatched
                    .Where(x => x.RelationType == query.RelationType)
                    .Select(x => x.LeaveWarehouseOrderId);
                queryable = queryable.Where(x => matched.Contains(x.Id));
            }
            if (!string.IsNullOrWhiteSpace(query.RelationNumber))
            {
                IQueryable<long?> matched = relationMatched
                    .Where(x => x.RelationNumber != null && x.RelationNumber.Contains(query.RelationNumber))
                    .Select(x => x.LeaveWarehouseOrderId);
                queryable = queryable.Where(x => matched.Contains(x.Id));
            }
            if (!string.IsNullOrWhiteSpace(query.RelationCustomerOrderNumber))
            {
                IQueryable<long?> matched = relationMatched
                    .Where(x => x.RelationCustomerOrderNumber != null && x.RelationCustomerOrderNumber.Contains(query.RelationCustomerOrderNumber))
                    .Select(x => x.LeaveWarehouseOrderId);
                queryable = queryable.Where(x => matched.Contains(x.Id));
            }
            if (!string.IsNullOrWhiteSpace(query.RelationCustomerPONumber))
            {
                IQueryable<long?> matched = relationMatched
                    .Where(x => x.RelationCustomerPONumber != null && x.RelationCustomerPONumber.Contains(query.RelationCustomerPONumber))
                    .Select(x => x.LeaveWarehouseOrderId);
                queryable = queryable.Where(x => matched.Contains(x.Id));
            }
        }

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<LeaveWarehouseOrderDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<LeaveWarehouseOrderDto>()
            .ToListAsync(cancellationToken);
        await FillSummariesAsync(list, cancellationToken);
        return new PagedResultDto<LeaveWarehouseOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 构建对账单
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>对账单; 无数据返回 null</returns>
    public async Task<StatementBillDto?> BuildStatementBillAsync(string month, long companyId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(month)
            || !DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime monthStart))
        {
            throw new UserFriendlyException($"月份{month}格式不正确!");
        }
        DateTime monthEnd = monthStart.AddMonths(1);

        IQueryable<LeaveWarehouseOrder> queryable = await _leaveWarehouseOrderRepository.GetQueryableAsync();
        List<LeaveWarehouseOrder> orders = await queryable
            .Where(x => x.CompanyId == companyId && x.CreationTime >= monthStart && x.CreationTime < monthEnd)
            .ToListAsync(cancellationToken);
        if (orders.Count == 0)
        {
            return null;
        }

        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        Company? company = await companyQueryable
            .Where(x => x.Id == companyId)
            .FirstOrDefaultAsync(cancellationToken);

        StatementBillDto bill = new()
        {
            Id = orders.Min(x => x.Id),
            CompanyId = companyId,
            CompanyCode = company is null ? string.Empty : company.Code,
            CompanyName = company is null ? string.Empty : company.Name,
            CompanyBillingAddress = company?.BillingAddress,
            Qty = orders.Sum(x => x.Qty),
            Money = orders.Sum(x => x.Money),
            CreatedOn = orders.Max(x => x.CreationTime)
        };

        List<long> orderIds = orders.Select(x => x.Id).ToList();
        IQueryable<LeaveWarehouseOrderItem> itemQueryable = await _leaveWarehouseOrderItemRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<Currency> currencyQueryable = await _currencyRepository.GetQueryableAsync();

        string currencyCode = string.Empty;
        if (company is not null)
        {
            long currencyId = company.CurrencyId;
            string? code = await currencyQueryable
                .Where(x => x.Id == currencyId)
                .Select(x => x.Code)
                .FirstOrDefaultAsync(cancellationToken);
            currencyCode = code ?? string.Empty;
        }

        List<StatementItemBillDto> statementItems = await (
            from item in itemQueryable
            join order in queryable on item.LeaveWarehouseOrderId equals order.Id
            where orderIds.Contains(order.Id)
            join batch in batchQueryable on item.LeaveStockBatchId equals batch.Id into batchGroup
            from batch in batchGroup.DefaultIfEmpty()
            join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
            from spu in spuGroup.DefaultIfEmpty()
            join salesSpu in salesSpuQueryable on item.SalesSpuId equals (long?)salesSpu.Id into salesSpuGroup
            from salesSpu in salesSpuGroup.DefaultIfEmpty()
            orderby order.Number, item.Id
            select new StatementItemBillDto
            {
                LeaveWarehouseOrderId = order.Id,
                Number = order.Number,
                LeaveStockBatchId = item.LeaveStockBatchId,
                LeaveStockBatchNumber = item.LeaveStockBatchNumber,
                RelationType = batch == null ? null : batch.RelationType,
                RelationId = batch == null ? (long?)null : batch.RelationId,
                RelationNumber = batch == null ? null : batch.RelationNumber,
                RelationCustomerOrderNumber = batch == null ? null : batch.RelationCustomerOrderNumber,
                RelationCustomerPONumber = batch == null ? null : batch.RelationCustomerPONumber,
                SalesSpuId = item.SalesSpuId,
                SalesSpuCode = salesSpu == null ? item.SalesSpuCode : salesSpu.Code,
                SalesSpuName = salesSpu == null ? null : salesSpu.Name,
                SpuId = item.SpuId,
                SpuCode = spu == null ? null : spu.Code,
                SpuName = spu == null ? null : spu.Name,
                Qty = item.Qty,
                Price = item.Price,
                CurrencyCode = currencyCode
            }).ToListAsync(cancellationToken);

        bill.StatementItems = statementItems;
        return bill;
    }

    /// <summary>
    /// 分页查询出仓单项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<PagedResultDto<LeaveWarehouseOrderItemQueryDto>> GetPageItemsAsync(GetPageLeaveWarehouseOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveWarehouseOrderItemViewJoinShape> queryable = await BuildItemViewQueryableAsync();

        if (!string.IsNullOrWhiteSpace(query.ProductType))
        {
            string productType = query.ProductType;
            queryable = queryable.Where(x => x.Order != null && x.Order.ProductType == productType);
        }
        if (!string.IsNullOrWhiteSpace(query.Number))
        {
            string number = query.Number;
            queryable = queryable.Where(x => x.Order != null && x.Order.Number.Contains(number));
        }
        if (!string.IsNullOrWhiteSpace(query.Type))
        {
            string type = query.Type;
            queryable = queryable.Where(x => x.Order != null && x.Order.Type == type);
        }
        if (query.CompanyId is not null)
        {
            long companyId = query.CompanyId.Value;
            queryable = queryable.Where(x => x.Order != null && x.Order.CompanyId == companyId);
        }
        if (!string.IsNullOrWhiteSpace(query.LeaveStockBatchNumber))
        {
            string leaveStockBatchNumber = query.LeaveStockBatchNumber;
            queryable = queryable.Where(x => x.Item.LeaveStockBatchNumber.Contains(leaveStockBatchNumber));
        }
        if (!string.IsNullOrWhiteSpace(query.RelationType))
        {
            string relationType = query.RelationType;
            queryable = queryable.Where(x => x.LeaveStockBatch != null && x.LeaveStockBatch.RelationType == relationType);
        }
        if (!string.IsNullOrWhiteSpace(query.RelationNumber))
        {
            string relationNumber = query.RelationNumber;
            queryable = queryable.Where(x => x.LeaveStockBatch != null && x.LeaveStockBatch.RelationNumber.Contains(relationNumber));
        }
        if (!string.IsNullOrWhiteSpace(query.RelationCustomerOrderNumber))
        {
            string relationCustomerOrderNumber = query.RelationCustomerOrderNumber;
            queryable = queryable.Where(x => x.LeaveStockBatch != null
                && x.LeaveStockBatch.RelationCustomerOrderNumber != null
                && x.LeaveStockBatch.RelationCustomerOrderNumber.Contains(relationCustomerOrderNumber));
        }
        if (!string.IsNullOrWhiteSpace(query.RelationCustomerPONumber))
        {
            string relationCustomerPONumber = query.RelationCustomerPONumber;
            queryable = queryable.Where(x => x.LeaveStockBatch != null
                && x.LeaveStockBatch.RelationCustomerPONumber != null
                && x.LeaveStockBatch.RelationCustomerPONumber.Contains(relationCustomerPONumber));
        }
        if (!string.IsNullOrWhiteSpace(query.CreatedByName))
        {
            string createdByName = query.CreatedByName;
            queryable = queryable.Where(x => x.Order != null && x.Order.Creator != null && x.Order.Creator.Contains(createdByName));
        }
        if (query.CreatedOnStart is not null)
        {
            DateTime createdOnStart = query.CreatedOnStart.Value;
            queryable = queryable.Where(x => x.Order != null && x.Order.CreationTime >= createdOnStart);
        }
        if (query.CreatedOnEnd is not null)
        {
            DateTime createdOnEnd = query.CreatedOnEnd.Value;
            queryable = queryable.Where(x => x.Order != null && x.Order.CreationTime <= createdOnEnd);
        }
        if (query.IsPrinted is not null)
        {
            bool isPrinted = query.IsPrinted.Value;
            queryable = queryable.Where(x => x.Order != null && x.Order.IsPrinted == isPrinted);
        }

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<LeaveWarehouseOrderItemQueryDto> list = await queryable
            .OrderByDescending(x => x.Order!.CreationTime)
            .ThenBy(x => x.Item.Id)
            .Select(x => new LeaveWarehouseOrderItemQueryDto
            {
                Id = x.Item.Id,
                LeaveWarehouseOrderId = x.Order == null ? 0L : x.Order.Id,
                ProductType = x.Order == null ? string.Empty : x.Order.ProductType,
                Type = x.Order == null ? string.Empty : x.Order.Type,
                Number = x.Order == null ? string.Empty : x.Order.Number,
                LeaveStockBatchId = x.Item.LeaveStockBatchId,
                LeaveStockBatchNumber = x.Item.LeaveStockBatchNumber,
                RelationType = x.LeaveStockBatch == null ? null : x.LeaveStockBatch.RelationType,
                RelationId = x.LeaveStockBatch == null ? (long?)null : x.LeaveStockBatch.RelationId,
                RelationNumber = x.LeaveStockBatch == null ? null : x.LeaveStockBatch.RelationNumber,
                RelationCustomerOrderNumber = x.LeaveStockBatch == null ? null : x.LeaveStockBatch.RelationCustomerOrderNumber,
                RelationCustomerPONumber = x.LeaveStockBatch == null ? null : x.LeaveStockBatch.RelationCustomerPONumber,
                CompanyId = x.Order == null ? 0L : x.Order.CompanyId,
                CompanyCode = x.Company == null ? null : x.Company.Code,
                CompanyName = x.Company == null ? null : x.Company.Name,
                SendCompanyId = x.Order == null ? 0L : x.Order.SendCompanyId,
                SendCompanyCode = x.SendCompany == null ? null : x.SendCompany.Code,
                SendCompanyName = x.SendCompany == null ? null : x.SendCompany.Name,
                Sender = x.Order == null ? null : x.Order.Sender,
                SenderTelephone = x.Order == null ? null : x.Order.SenderTelephone,
                SendArea = x.Order == null ? null : x.Order.SendArea,
                SendAddress = x.Order == null ? null : x.Order.SendAddress,
                DeliveryCompanyId = x.Order == null ? 0L : x.Order.DeliveryCompanyId,
                DeliveryCompanyCode = x.DeliveryCompany == null ? null : x.DeliveryCompany.Code,
                DeliveryCompanyName = x.DeliveryCompany == null ? null : x.DeliveryCompany.Name,
                Deliveryer = x.Order == null ? null : x.Order.Deliveryer,
                DeliveryerTelephone = x.Order == null ? null : x.Order.DeliveryerTelephone,
                DeliveryArea = x.Order == null ? null : x.Order.DeliveryArea,
                DeliveryAddress = x.Order == null ? null : x.Order.DeliveryAddress,
                SalesSpuId = x.Item.SalesSpuId,
                SalesSpuCode = x.SalesSpu == null ? x.Item.SalesSpuCode : x.SalesSpu.Code,
                SalesSpuName = x.SalesSpu == null ? null : x.SalesSpu.Name,
                SpuId = x.Item.SpuId,
                SpuCode = x.Spu == null ? null : x.Spu.Code,
                SpuName = x.Spu == null ? null : x.Spu.Name,
                Qty = x.Item.Qty,
                Price = x.Item.Price,
                IsPrinted = x.Order != null && x.Order.IsPrinted,
                Remark = x.Item.Remark,
                PrinterId = x.Order == null ? null : x.Order.PrinterId,
                Printer = x.Order == null ? null : x.Order.Printer,
                PrintedTime = x.Order == null ? null : x.Order.PrintedTime,
                CreationTime = x.Order == null ? default : x.Order.CreationTime,
                Creator = x.Order == null ? string.Empty : x.Order.Creator
            })
            .PageBy(query)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveWarehouseOrderItemQueryDto>(totalCount, list);
    }

    /// <summary>
    /// 构建出仓单项视图查询(连接出仓单/出库批次/公司/发货公司/收货公司/销售产品/产品)
    /// </summary>
    /// <returns>查询对象</returns>
    private async Task<IQueryable<LeaveWarehouseOrderItemViewJoinShape>> BuildItemViewQueryableAsync()
    {
        IQueryable<LeaveWarehouseOrderItem> itemQueryable = await _leaveWarehouseOrderItemRepository.GetQueryableAsync();
        IQueryable<LeaveWarehouseOrder> orderQueryable = await _leaveWarehouseOrderRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();

        return from item in itemQueryable
               join order in orderQueryable on item.LeaveWarehouseOrderId equals (long?)order.Id into orderGroup
               from order in orderGroup.DefaultIfEmpty()
               join batch in batchQueryable on item.LeaveStockBatchId equals batch.Id into batchGroup
               from batch in batchGroup.DefaultIfEmpty()
               join company in companyQueryable on (order == null ? 0L : order.CompanyId) equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               join sendCompany in companyQueryable on (order == null ? 0L : order.SendCompanyId) equals sendCompany.Id into sendCompanyGroup
               from sendCompany in sendCompanyGroup.DefaultIfEmpty()
               join deliveryCompany in companyQueryable on (order == null ? 0L : order.DeliveryCompanyId) equals deliveryCompany.Id into deliveryCompanyGroup
               from deliveryCompany in deliveryCompanyGroup.DefaultIfEmpty()
               join salesSpu in salesSpuQueryable on item.SalesSpuId equals (long?)salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               select new LeaveWarehouseOrderItemViewJoinShape
               {
                   Item = item,
                   Order = order,
                   LeaveStockBatch = batch,
                   Company = company,
                   SendCompany = sendCompany,
                   DeliveryCompany = deliveryCompany,
                   SalesSpu = salesSpu,
                   Spu = spu
               };
    }

    /// <summary>
    /// 回填汇总字段(公司/发货公司/收货公司)
    /// </summary>
    /// <param name="list">出仓单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillSummariesAsync(List<LeaveWarehouseOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }
        List<long> companyIds = list
            .SelectMany(x => new[] { x.CompanyId, x.SendCompanyId, x.DeliveryCompanyId })
            .Distinct()
            .ToList();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        Dictionary<long, Company> companies = await companyQueryable
            .Where(x => companyIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        foreach (LeaveWarehouseOrderDto dto in list)
        {
            if (companies.TryGetValue(dto.CompanyId, out Company? company))
            {
                dto.CompanyCode = company.Code;
                dto.CompanyName = company.Name;
                dto.CompanyBillingAddress = company.BillingAddress;
            }
            if (companies.TryGetValue(dto.SendCompanyId, out Company? sendCompany))
            {
                dto.SendCompanyCode = sendCompany.Code;
                dto.SendCompanyName = sendCompany.Name;
            }
            if (companies.TryGetValue(dto.DeliveryCompanyId, out Company? deliveryCompany))
            {
                dto.DeliveryCompanyCode = deliveryCompany.Code;
                dto.DeliveryCompanyName = deliveryCompany.Name;
            }
        }
    }

    /// <summary>
    /// 回填明细与审计日志
    /// </summary>
    /// <param name="list">出仓单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<LeaveWarehouseOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }
        await FillSummariesAsync(list, cancellationToken);

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<LeaveWarehouseOrderItemJoinShape> itemQueryable = await BuildItemQueryableAsync(ids);
        List<LeaveWarehouseOrderItemDto> items = await itemQueryable.ProjectToType<LeaveWarehouseOrderItemDto>().ToListAsync(cancellationToken);
        ILookup<long, LeaveWarehouseOrderItemDto> lookup = items.ToLookup(x => x.LeaveWarehouseOrderId);

        foreach (LeaveWarehouseOrderDto dto in list)
        {
            dto.LeaveWarehouseOrderItems = lookup[dto.Id].ToList();
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(LeaveWarehouseOrder), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 构建出仓单项查询(连接出库批次/产品/销售产品/币种)
    /// </summary>
    /// <param name="orderIds">出仓单Id列表</param>
    /// <returns>查询对象</returns>
    private async Task<IQueryable<LeaveWarehouseOrderItemJoinShape>> BuildItemQueryableAsync(List<long> orderIds)
    {
        IQueryable<LeaveWarehouseOrderItem> itemQueryable = await _leaveWarehouseOrderItemRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<Currency> currencyQueryable = await _currencyRepository.GetQueryableAsync();

        return from item in itemQueryable
               where item.LeaveWarehouseOrderId != null && orderIds.Contains(item.LeaveWarehouseOrderId.Value)
               join batch in batchQueryable on item.LeaveStockBatchId equals batch.Id into batchGroup
               from batch in batchGroup.DefaultIfEmpty()
               join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join salesSpu in salesSpuQueryable on item.SalesSpuId equals (long?)salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join company in companyQueryable on (batch == null ? 0L : batch.CompanyId) equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               join currency in currencyQueryable on (company == null ? 0L : company.CurrencyId) equals currency.Id into currencyGroup
               from currency in currencyGroup.DefaultIfEmpty()
               orderby item.Id
               select new LeaveWarehouseOrderItemJoinShape
               {
                   Item = item,
                   LeaveStockBatch = batch,
                   Spu = spu,
                   SalesSpu = salesSpu,
                   Currency = currency
               };
    }
}
