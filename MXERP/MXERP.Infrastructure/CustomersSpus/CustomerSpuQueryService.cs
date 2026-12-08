using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.CustomersSpus.Queries;
using MXERP.Domain.Attachments;
using MXERP.Domain.Brands;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.CustomersSpus;

/// <summary>
/// 客人产品查询服务实现: 对应 Java 侧 CustomerSpuQueryServiceImpl + CustomerSpuQueryMapper.xml
/// <para>XML 的 FROM 段是 CustomerSpu cs LEFT JOIN SalesSpu s LEFT JOIN Company c ON c.Id = s.CompanyId LEFT JOIN Brand b,
/// 注意公司信息取自销售产品所属公司, 不是客人产品自己的列。</para>
/// <para>Java 每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>attachmentIds 在 Java 里是嵌套 select getIdsByCustomerSpuId, 这里取回主表数据后按 OwnerType + OwnerId 批量回填。</para>
/// </summary>
[ScopedService]
public class CustomerSpuQueryService : ICustomerSpuQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly IAttachmentQueryService _attachmentQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attachmentQueryService">附件查询服务: 回填附件Id集合</param>
    /// <param name="context">只读数据库上下文</param>
    public CustomerSpuQueryService(
        MXERPReadOnlyDbContext context,
        IAttachmentQueryService attachmentQueryService)
    {
        _context = context;
        _attachmentQueryService = attachmentQueryService;
    }

    /// <inheritdoc />
    public async Task<CustomerSpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        CustomerSpuDto? dto = await (await BuildJoinQueryAsync())
            .Where(x => x.CustomerSpu.Id == id)
            .ProjectToType<CustomerSpuDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (dto is null)
        {
            return null;
        }

        await FillAttachmentIdsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<List<CustomerSpuDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<CustomerSpuJoinShape> queryable = await BuildJoinQueryAsync();

        List<CustomerSpuDto> list = await queryable
            .OrderByDescending(x => x.CustomerSpu.CreationTime)
            .ThenByDescending(x => x.CustomerSpu.Id)
            .ProjectToType<CustomerSpuDto>()
            .ToListAsync(cancellationToken);

        await FillAttachmentIdsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CustomerSpuDto>> GetPageAsync(GetPageCustomerSpusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // WhereIf: 条件不成立时原样返回, 与 Java XML 里的 <if> 分支一一对应
        IQueryable<CustomerSpuJoinShape> queryable = (await BuildJoinQueryAsync())
            .Where(x => x.CustomerSpu.ProductType == query.ProductType)
            .WhereIf(query.CompanyId.HasValue && query.CompanyId.Value > 0, x => x.SalesSpu != null && x.SalesSpu.CompanyId == query.CompanyId!.Value)
            .WhereIf(!query.SalesSpuCode.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code.Contains(query.SalesSpuCode!))
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.CustomerSpu.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.CustomerSpu.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<CustomerSpuDto> list = await queryable
            .OrderByDescending(x => x.CustomerSpu.CreationTime)
            .ThenByDescending(x => x.CustomerSpu.Id)
            .PageBy(query)
            .ProjectToType<CustomerSpuDto>()
            .ToListAsync(cancellationToken);

        await FillAttachmentIdsAsync(list, cancellationToken);
        return new PagedResultDto<CustomerSpuDto>(totalCount, list);
    }

    /// <summary>
    /// 构造「客人产品左连接销售产品/公司/品牌」的查询
    /// <para>对应 XML: FROM CustomerSpu cs LEFT JOIN SalesSpu s ON s.Id = cs.SalesSpuId LEFT JOIN Company c ON c.Id = s.CompanyId LEFT JOIN Brand b ON b.Id = cs.BrandId</para>
    /// </summary>
    /// <returns>连接后的查询</returns>
    private async Task<IQueryable<CustomerSpuJoinShape>> BuildJoinQueryAsync()
    {
        IQueryable<CustomerSpu> customerSpus = _context.CustomerSpu;
        IQueryable<SalesSpu> salesSpus = _context.SalesSpu;
        IQueryable<Company> companies = _context.Company;
        IQueryable<Brand> brands = _context.Brand;

        return from customerSpu in customerSpus
               join salesSpu in salesSpus on customerSpu.SalesSpuId equals salesSpu.Id into salesSpuJoin
               from salesSpu in salesSpuJoin.DefaultIfEmpty()
               join company in companies on (long?)salesSpu.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               join brand in brands on customerSpu.BrandId equals brand.Id into brandJoin
               from brand in brandJoin.DefaultIfEmpty()
               select new CustomerSpuJoinShape
               {
                   CustomerSpu = customerSpu,
                   SalesSpu = salesSpu,
                   Company = company,
                   Brand = brand
               };
    }

    /// <summary>
    /// 回填附件Id集合: 对应 Java 侧 AttachmentQueryMapper.getIdsByCustomerSpuId 的嵌套 select
    /// </summary>
    /// <param name="list">客人产品列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>表示回填过程的任务</returns>
    private async Task FillAttachmentIdsAsync(List<CustomerSpuDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        // C# 侧写入的持有者类型是枚举成员名 CustomerLens, 与 Java 枚举 code 一致
        foreach (CustomerSpuDto dto in list)
        {
            List<AttachmentDto> attachments = await _attachmentQueryService.GetListByOwnerAsync(
                nameof(AttachmentOwnerTypeEnum.CustomerLens),
                dto.Id,
                cancellationToken
            );

            dto.AttachmentIds = [.. attachments.Select(x => x.Id)];
        }
    }
}