using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Departments.Queries;
using MXERP.Application.OrderEvents.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.OrderEvents;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.OrderEvents;

/// <summary>
/// 订单事件查询服务实现: 对应 Java 侧 OrderEventQueryServiceImpl + OrderEventQueryMapper.xml
/// <para>Java 用 MyBatis 的嵌套 collection(eager) 一次性拉出 departments / orderEventItems / companies;
/// C# 侧先取主表(分页/单条), 再按外键批量回填三层集合, 避免 N+1。</para>
/// <para>Java XML 里每处 AND IsDeleted = 0 由 Snow 的全局软删过滤器负责, 这里不重复。</para>
/// <para>部门用 DepartmentJoinShape + DepartmentMappingProfile 摊平(与 DepartmentQueryService 同一套映射),
/// 公司用 CompanyJoinShape + CompanyMappingProfile 摊平(与 CompanyQueryService 同一套映射)。</para>
/// </summary>
[ScopedService]
public class OrderEventQueryService : IOrderEventQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public OrderEventQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<OrderEventDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<OrderEvent> orderEvents = _context.OrderEvent;

        OrderEvent? model = await orderEvents
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (model is null)
        {
            return null;
        }

        OrderEventDto dto = MapBasic(model);
        await FillCollectionsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<OrderEventDto>> GetPageAsync(GetPageOrderEventsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<OrderEvent> orderEvents = _context.OrderEvent;

        // 与 Java 侧 getPage 一致: 无过滤条件, ORDER BY e.CreatedOn DESC
        int totalCount = await orderEvents.CountAsync(cancellationToken);

        List<OrderEvent> models = await orderEvents
            .AsNoTracking()
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        List<OrderEventDto> items = models.Select(MapBasic).ToList();
        await FillCollectionsAsync(items, cancellationToken);

        return new PagedResultDto<OrderEventDto>(totalCount, items);
    }

    /// <summary>
    /// 主表实体摊平成响应(审计字段一并带出)
    /// </summary>
    /// <param name="model">订单事件实体</param>
    /// <returns>订单事件响应</returns>
    private static OrderEventDto MapBasic(OrderEvent model)
    {
        return new OrderEventDto
        {
            Id = model.Id,
            OrderType = model.OrderType,
            OrderStatus = model.OrderStatus,
            To = model.To,
            Cc = model.Cc,
            Subject = model.Subject,
            Template = model.Template,
            Remark = model.Remark,
            CreatorId = model.CreatorId,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
            LastModifierId = model.LastModifierId,
            LastModifier = model.LastModifier,
            LastModificationTime = model.LastModificationTime,
        };
    }

    /// <summary>
    /// 批量回填部门、事件项、事件项公司三层集合
    /// </summary>
    /// <param name="dtos">已映射的主表响应</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillCollectionsAsync(List<OrderEventDto> dtos, CancellationToken cancellationToken)
    {
        if (dtos.Count == 0)
        {
            return;
        }

        List<long> orderEventIds = dtos.Select(x => x.Id).ToList();

        await FillDepartmentsAsync(dtos, orderEventIds, cancellationToken);
        await FillOrderEventItemsAsync(dtos, orderEventIds, cancellationToken);
    }

    /// <summary>
    /// 回填部门列表: 对应 Java 侧 DepartmentQueryMapper.getListByOrderEventId(无 ORDER BY)
    /// </summary>
    /// <param name="dtos">主表响应</param>
    /// <param name="orderEventIds">订单事件Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDepartmentsAsync(List<OrderEventDto> dtos, List<long> orderEventIds, CancellationToken cancellationToken)
    {
        IQueryable<OrderEventDepartment> orderEventDepartments = _context.OrderEventDepartment;

        List<OrderEventDepartment> relations = await orderEventDepartments
            .AsNoTracking()
            .Where(x => x.OrderEventId != null && orderEventIds.Contains(x.OrderEventId!.Value))
            .ToListAsync(cancellationToken);

        if (relations.Count == 0)
        {
            return;
        }

        List<long> departmentIds = relations.Select(x => x.DepartmentId).Distinct().ToList();

        IQueryable<Department> departments = _context.Department;
        IQueryable<Company> companies = _context.Company;

        List<DepartmentDto> departmentDtos = await BuildDepartmentQuery(departments, companies)
            .Where(x => departmentIds.Contains(x.Department.Id))
            .ProjectToType<DepartmentDto>()
            .ToListAsync(cancellationToken);

        Dictionary<long, DepartmentDto> departmentMap = departmentDtos.ToDictionary(x => x.Id);

        ILookup<long, long> relationLookup = relations.ToLookup(x => x.OrderEventId!.Value, x => x.DepartmentId);

        foreach (OrderEventDto dto in dtos)
        {
            dto.Departments = relationLookup[dto.Id]
                .Where(departmentMap.ContainsKey)
                .Select(x => departmentMap[x])
                .ToList();
        }
    }

    /// <summary>
    /// 回填事件项及其公司: 对应 Java 侧 OrderEventItemQueryMapper.getListByOrderEventId(ORDER BY i.Id)
    /// 与 CompanyQueryMapper.getListByOrderEventItemId(ORDER BY c.CreatedOn DESC)
    /// </summary>
    /// <param name="dtos">主表响应</param>
    /// <param name="orderEventIds">订单事件Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillOrderEventItemsAsync(List<OrderEventDto> dtos, List<long> orderEventIds, CancellationToken cancellationToken)
    {
        IQueryable<OrderEventItem> orderEventItems = _context.OrderEventItem;

        List<OrderEventItem> items = await orderEventItems
            .AsNoTracking()
            .Where(x => x.OrderEventId != null && orderEventIds.Contains(x.OrderEventId!.Value))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            return;
        }

        List<long> itemIds = items.Select(x => x.Id).ToList();

        IQueryable<OrderEventItemCompany> orderEventItemCompanies = _context.OrderEventItemCompany;

        List<OrderEventItemCompany> itemCompanies = await orderEventItemCompanies
            .AsNoTracking()
            .Where(x => x.OrderEventItemId != null && itemIds.Contains(x.OrderEventItemId!.Value))
            .ToListAsync(cancellationToken);

        Dictionary<long, CompanyDto> companyMap = await LoadCompanyMapAsync(itemCompanies, cancellationToken);

        ILookup<long, long> companyLookup = itemCompanies.ToLookup(x => x.OrderEventItemId!.Value, x => x.CompanyId);

        List<OrderEventItemDto> itemDtos = items.Select(x => new OrderEventItemDto
        {
            Id = x.Id,
            OrderEventId = x.OrderEventId ?? 0L,
            To = x.To,
            Cc = x.Cc,
            Remark = x.Remark,
            Companies = companyLookup[x.Id]
                .Where(companyMap.ContainsKey)
                .Select(y => companyMap[y])
                .ToList(),
        }).ToList();

        ILookup<long, OrderEventItemDto> itemLookup = itemDtos.ToLookup(x => x.OrderEventId);

        foreach (OrderEventDto dto in dtos)
        {
            dto.OrderEventItems = itemLookup[dto.Id].ToList();
        }
    }

    /// <summary>
    /// 按中间表里的公司Id批量取公司(左连接币种), 并按 Java 侧 ORDER BY c.CreatedOn DESC 排序
    /// </summary>
    /// <param name="itemCompanies">事件项-公司中间表行</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>公司Id到公司响应的映射</returns>
    private async Task<Dictionary<long, CompanyDto>> LoadCompanyMapAsync(List<OrderEventItemCompany> itemCompanies, CancellationToken cancellationToken)
    {
        if (itemCompanies.Count == 0)
        {
            return [];
        }

        List<long> companyIds = itemCompanies.Select(x => x.CompanyId).Distinct().ToList();

        IQueryable<Company> companies = _context.Company;
        IQueryable<CurrencyEntity> currencies = _context.Currency;

        List<CompanyDto> companyDtos = await BuildCompanyQuery(companies, currencies)
            .Where(x => companyIds.Contains(x.Company.Id))
            .OrderByDescending(x => x.Company.CreationTime)
            .ThenByDescending(x => x.Company.Id)
            .ProjectToType<CompanyDto>()
            .ToListAsync(cancellationToken);

        return companyDtos.ToDictionary(x => x.Id);
    }

    /// <summary>
    /// 组装「部门左连接公司、再左连接父部门」的中间投影(与 DepartmentQueryService 同一套形状)
    /// </summary>
    /// <param name="departments">部门查询</param>
    /// <param name="companies">公司查询</param>
    /// <returns>带公司与父部门实体的中间形状</returns>
    private static IQueryable<DepartmentJoinShape> BuildDepartmentQuery(IQueryable<Department> departments, IQueryable<Company> companies)
    {
        return from department in departments
               join company in companies on department.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               join parent in departments on department.ParentId equals (long?)parent.Id into parentJoin
               from parent in parentJoin.DefaultIfEmpty()
               select new DepartmentJoinShape
               {
                   Department = department,
                   Company = company,
                   Parent = parent,
               };
    }

    /// <summary>
    /// 组装「公司左连接币种」的中间投影(与 CompanyQueryService 同一套形状)
    /// </summary>
    /// <param name="companies">公司查询</param>
    /// <param name="currencies">币种查询</param>
    /// <returns>带币种实体的中间形状</returns>
    private static IQueryable<CompanyJoinShape> BuildCompanyQuery(IQueryable<Company> companies, IQueryable<CurrencyEntity> currencies)
    {
        return from company in companies
               join currency in currencies on company.CurrencyId equals currency.Id into currencyJoin
               from currency in currencyJoin.DefaultIfEmpty()
               select new CompanyJoinShape
               {
                   Company = company,
                   Currency = currency,
               };
    }
}