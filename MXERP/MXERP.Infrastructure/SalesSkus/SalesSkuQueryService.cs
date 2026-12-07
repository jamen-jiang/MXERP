using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SalesSkus.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.SalesSkus;
using MXERP.Domain.SalesSpus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SalesSkus;

/// <summary>
/// 销售SKU查询服务
/// </summary>
[ScopedService]
public sealed class SalesSkuQueryService : ISalesSkuQueryService
{
    /// <summary>
    /// 属性键名白名单, 防止拼接到 JSON_VALUE 路径时被注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is Snow.EntityFrameworkCore.EfUnitOfWork unitOfWork
            ? unitOfWork.GetDbContext<MXERPDbContext>()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;
    private readonly IReadOnlyRepository<SalesSku> _salesSkuRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    /// <param name="salesSkuRepository">销售SKU仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    public SalesSkuQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<SalesSku> salesSkuRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _salesSkuRepository = salesSkuRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
    }

    /// <inheritdoc />
    public async Task<SalesSkuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SalesSkuJoinShape> queryable = await BuildJoinQueryAsync(null, cancellationToken);

        return await queryable
            .Where(x => x.SalesSku.Id == id)
            .ProjectToType<SalesSkuDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SalesSkuDto>> GetPageAsync(GetPageSalesSkusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SalesSkuJoinShape> queryable = await BuildJoinQueryAsync(query.KeyAttributes, cancellationToken);

        string productType = query.ProductType;
        queryable = queryable.Where(x => x.SalesSku.ProductType == productType);

        if (query.CompanyId is > 0)
        {
            long companyId = query.CompanyId.Value;
            queryable = queryable.Where(x => x.SalesSku.CompanyId == companyId);
        }

        if (!string.IsNullOrWhiteSpace(query.SalesSpuCode))
        {
            string salesSpuCode = query.SalesSpuCode!;
            queryable = queryable.Where(x => x.SalesSpu != null && x.SalesSpu.Code.Contains(salesSpuCode));
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<SalesSkuDto> items = await queryable
            .OrderByDescending(x => x.SalesSku.CreationTime)
            .ThenByDescending(x => x.SalesSku.Id)
            .PageBy(query)
            .ProjectToType<SalesSkuDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SalesSkuDto>(totalCount, items);
    }

    /// <summary>
    /// 构造连接查询: 销售SKU + 公司 + 销售产品
    /// </summary>
    /// <param name="keyAttributes">关键属性过滤条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>连接查询</returns>
    /// <remarks>
    /// EF Core 没有 JsonValue 函数, JSON_VALUE 逐键精确匹配只能走原生 SQL,
    /// 与 Java 侧 JSON_VALUE(sk.KeyAttributes, CONCAT('$.', key)) = value 等价。
    /// 键名先过白名单正则, 值一律参数化。
    /// </remarks>
    private async Task<IQueryable<SalesSkuJoinShape>> BuildJoinQueryAsync(Dictionary<string, string?>? keyAttributes, CancellationToken cancellationToken)
    {
        IQueryable<SalesSku> salesSkuQueryable = await BuildSalesSkuQueryableAsync(keyAttributes, cancellationToken);
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();

        return from salesSku in salesSkuQueryable
               join company in companyQueryable on salesSku.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               join salesSpu in salesSpuQueryable on salesSku.SalesSpuId equals salesSpu.Id into salesSpuJoin
               from salesSpu in salesSpuJoin.DefaultIfEmpty()
               select new SalesSkuJoinShape
               {
                   SalesSku = salesSku,
                   Company = company,
                   SalesSpu = salesSpu,
               };
    }

    private async Task<IQueryable<SalesSku>> BuildSalesSkuQueryableAsync(Dictionary<string, string?>? keyAttributes, CancellationToken cancellationToken)
    {
        if (keyAttributes is null || keyAttributes.Count == 0)
        {
            return await _salesSkuRepository.GetQueryableAsync();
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
            return await _salesSkuRepository.GetQueryableAsync();
        }

        string sql = "SELECT * FROM SalesSku WHERE " + string.Join(" AND ", conditions);
        MXERPDbContext dbContext = DbContext;
        cancellationToken.ThrowIfCancellationRequested();

        return dbContext.Set<SalesSku>().FromSqlRaw(sql, parameters.ToArray()).AsNoTracking();
    }
}
