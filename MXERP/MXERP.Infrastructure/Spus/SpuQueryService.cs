using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Spus.Queries;
using MXERP.Domain.Attachments;
using MXERP.Domain.Companies;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuCompanies;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;
using SpuBrandEntity = MXERP.Domain.SpuBrands.SpuBrand;
using SupplierEntity = MXERP.Domain.Suppliers.Supplier;
using TaxRateEntity = MXERP.Domain.TaxRates.TaxRate;
using UnitEntity = MXERP.Domain.Units.Unit;

namespace MXERP.Infrastructure.Spus;

/// <summary>
/// 产品查询服务实现: 对应 Java 侧 SpuQueryServiceImpl + SpuQueryMapper.xml
/// <para>Java 用 LEFT JOIN 取供应商/品牌/币种/单位/税率的代码与名称, 这里同样左连接后投影成
/// <see cref="SpuJoinShape"/>, 再由 <see cref="SpuMappingProfile"/> 摊平成 <see cref="SpuDto"/>。</para>
/// <para>Java 用 MyBatis 嵌套 select 拉附件Id与公司列表; 这里在取完主表后按产品Id批量回填, 避免 N+1。</para>
/// <para>属性过滤沿用 Java 的 JSON_VALUE 动态拼接: 键名先过白名单正则, 值走参数化。</para>
/// </summary>
[ScopedService]
public sealed class SpuQueryService : ISpuQueryService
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
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<SupplierEntity> _supplierRepository;
    private readonly IReadOnlyRepository<SpuBrandEntity> _spuBrandRepository;
    private readonly IReadOnlyRepository<CurrencyEntity> _currencyRepository;
    private readonly IReadOnlyRepository<UnitEntity> _unitRepository;
    private readonly IReadOnlyRepository<TaxRateEntity> _taxRateRepository;
    private readonly IReadOnlyRepository<SpuCompany> _spuCompanyRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly ICompanyQueryService _companyQueryService;
    private readonly IAttachmentQueryService _attachmentQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="spuBrandRepository">产品品牌仓储</param>
    /// <param name="currencyRepository">币种仓储</param>
    /// <param name="unitRepository">单位仓储</param>
    /// <param name="taxRateRepository">税率仓储</param>
    /// <param name="spuCompanyRepository">产品公司关联仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="companyQueryService">公司查询服务: 公司列表要求带币种代码与联系人, 直接复用</param>
    /// <param name="attachmentQueryService">附件查询服务</param>
    public SpuQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<SupplierEntity> supplierRepository,
        IReadOnlyRepository<SpuBrandEntity> spuBrandRepository,
        IReadOnlyRepository<CurrencyEntity> currencyRepository,
        IReadOnlyRepository<UnitEntity> unitRepository,
        IReadOnlyRepository<TaxRateEntity> taxRateRepository,
        IReadOnlyRepository<SpuCompany> spuCompanyRepository,
        IReadOnlyRepository<Company> companyRepository,
        ICompanyQueryService companyQueryService,
        IAttachmentQueryService attachmentQueryService)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _spuBrandRepository = spuBrandRepository;
        _currencyRepository = currencyRepository;
        _unitRepository = unitRepository;
        _taxRateRepository = taxRateRepository;
        _spuCompanyRepository = spuCompanyRepository;
        _companyRepository = companyRepository;
        _companyQueryService = companyQueryService;
        _attachmentQueryService = attachmentQueryService;
    }

    /// <inheritdoc />
    public async Task<SpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<SpuJoinShape> queryable = await BuildJoinQueryAsync(null, cancellationToken);

        SpuDto? dto = await queryable
            .Where(x => x.Spu.Id == id)
            .ProjectToType<SpuDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillAttachmentsAsync([dto], cancellationToken);
        await FillCompaniesAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<List<SpuDto>> GetListAsync(GetSpusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SpuJoinShape> queryable = await BuildJoinQueryAsync(null, cancellationToken);

        List<long> ids = query.ParseIds();
        List<string> codes = query.ParseCodes();

        IQueryable<SpuJoinShape> filtered = queryable.Where(x => x.Spu.ProductType == query.ProductType);

        if (!string.IsNullOrWhiteSpace(query.Code))
        {
            // 与 Java SpuQueryMapper.getList 一致: 模糊匹配代码, 或命中 uniqueValues 解析出的 Id / 代码
            string code = query.Code!;
            bool hasIds = ids.Count > 0;
            bool hasCodes = codes.Count > 0;
            filtered = filtered.Where(x => x.Spu.Code.Contains(code)
                || (hasIds && ids.Contains(x.Spu.Id))
                || (hasCodes && codes.Contains(x.Spu.Code)));
        }

        List<SpuDto> dtos = await filtered
            .OrderByDescending(x => ids.Contains(x.Spu.Id))
            .ThenByDescending(x => codes.Contains(x.Spu.Code))
            .ThenBy(x => x.Spu.Code)
            .ProjectToType<SpuDto>()
            .ToListAsync(cancellationToken);

        await FillAttachmentsAsync(dtos, cancellationToken);
        await FillCompaniesAsync(dtos, cancellationToken);
        return dtos;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuDto>> GetPageAsync(GetPageSpusQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<SpuJoinShape> queryable = await BuildJoinQueryAsync(query.Attributes, cancellationToken);

        queryable = queryable
            .Where(x => x.Spu.ProductType == query.ProductType)
            .WhereIf(query.SupplierId.HasValue && query.SupplierId.Value > 0, x => x.Spu.SupplierId == query.SupplierId!.Value)
            .WhereIf(query.BrandId.HasValue && query.BrandId.Value > 0, x => x.Spu.BrandId == query.BrandId!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(query.Code), x => x.Spu.Code.Contains(query.Code!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.Name), x => x.Spu.Name.Contains(query.Name!));

        long totalCount = await queryable.LongCountAsync(cancellationToken);

        List<SpuDto> dtos = await queryable
            .OrderByDescending(x => x.Spu.CreationTime)
            .ThenByDescending(x => x.Spu.Id)
            .PageBy(query)
            .ProjectToType<SpuDto>()
            .ToListAsync(cancellationToken);

        await FillAttachmentsAsync(dtos, cancellationToken);
        await FillCompaniesAsync(dtos, cancellationToken);

        return new PagedResultDto<SpuDto>(totalCount, dtos);
    }

    /// <summary>
    /// 构造「产品左连接供应商/品牌/币种/单位/税率」的查询
    /// </summary>
    /// <param name="attributes">属性过滤条件, 为空表示不过滤</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>可继续拼接的查询</returns>
    private async Task<IQueryable<SpuJoinShape>> BuildJoinQueryAsync(
        Dictionary<string, string?>? attributes,
        CancellationToken cancellationToken)
    {
        IQueryable<Spu> spus = await BuildSpuQueryableAsync(attributes, cancellationToken);
        IQueryable<SupplierEntity> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<SpuBrandEntity> brands = await _spuBrandRepository.GetQueryableAsync();
        IQueryable<CurrencyEntity> currencies = await _currencyRepository.GetQueryableAsync();
        IQueryable<UnitEntity> units = await _unitRepository.GetQueryableAsync();
        IQueryable<TaxRateEntity> taxRates = await _taxRateRepository.GetQueryableAsync();

        return from spu in spus
               join supplier in suppliers on spu.SupplierId equals supplier.Id into supplierJoin
               from supplier in supplierJoin.DefaultIfEmpty()
               join brand in brands on spu.BrandId equals brand.Id into brandJoin
               from brand in brandJoin.DefaultIfEmpty()
               join currency in currencies on spu.CurrencyId equals currency.Id into currencyJoin
               from currency in currencyJoin.DefaultIfEmpty()
               join unit in units on spu.UnitId equals unit.Id into unitJoin
               from unit in unitJoin.DefaultIfEmpty()
               join taxRate in taxRates on spu.TaxRateId equals taxRate.Id into taxRateJoin
               from taxRate in taxRateJoin.DefaultIfEmpty()
               select new SpuJoinShape
               {
                   Spu = spu,
                   Supplier = supplier,
                   SpuBrand = brand,
                   Currency = currency,
                   Unit = unit,
                   TaxRate = taxRate,
               };
    }

    /// <summary>
    /// 构造产品主表查询: 有属性过滤时走 JSON_VALUE 原生 SQL, 否则走普通查询
    /// </summary>
    /// <param name="attributes">属性过滤条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品查询</returns>
    private async Task<IQueryable<Spu>> BuildSpuQueryableAsync(
        Dictionary<string, string?>? attributes,
        CancellationToken cancellationToken)
    {
        if (attributes is null || attributes.Count == 0)
        {
            return await _spuRepository.GetQueryableAsync();
        }

        List<string> conditions = ["IsDeleted = 0"];
        List<object> parameters = [];
        foreach (KeyValuePair<string, string?> pair in attributes)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || !AttributeKeyPattern.IsMatch(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
            {
                continue;
            }

            conditions.Add("JSON_VALUE(Attributes, '$." + pair.Key + "') = {" + parameters.Count + "}");
            parameters.Add(pair.Value!);
        }

        if (parameters.Count == 0)
        {
            return await _spuRepository.GetQueryableAsync();
        }

        string sql = "SELECT * FROM Spu WHERE " + string.Join(" AND ", conditions);
        MXERPDbContext dbContext = DbContext;
        cancellationToken.ThrowIfCancellationRequested();

        return dbContext.Set<Spu>().FromSqlRaw(sql, parameters.ToArray()).AsNoTracking();
    }

    /// <summary>
    /// 批量回填附件Id(对应 Java 的 AttachmentQueryMapper.getIdsBySpuId 嵌套 select)
    /// </summary>
    /// <param name="dtos">产品列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillAttachmentsAsync(List<SpuDto> dtos, CancellationToken cancellationToken)
    {
        foreach (SpuDto dto in dtos)
        {
            List<AttachmentDto> attachments = await _attachmentQueryService.GetListByOwnerAsync(
                nameof(AttachmentOwnerTypeEnum.Spu),
                dto.Id,
                cancellationToken);

            dto.AttachmentIds = [.. attachments.Select(x => x.Id)];
        }
    }

    /// <summary>
    /// 批量回填公司列表(对应 Java 的 CompanyQueryMapper.getListBySpuId 嵌套 select)
    /// <para>Java 是 INNER JOIN Spu_Company 后按公司创建时间倒序; 这里先取关联表再按公司Id批量查公司,
    /// 公司详情复用 <see cref="ICompanyQueryService"/>, 保证币种代码与联系人一并带出。</para>
    /// </summary>
    /// <param name="dtos">产品列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillCompaniesAsync(List<SpuDto> dtos, CancellationToken cancellationToken)
    {
        if (dtos.Count == 0)
        {
            return;
        }

        List<long> spuIds = [.. dtos.Select(x => x.Id)];

        IQueryable<SpuCompany> spuCompanies = await _spuCompanyRepository.GetQueryableAsync();
        List<SpuCompany> links = await spuCompanies
            .Where(x => spuIds.Contains(x.SpuId))
            .ToListAsync(cancellationToken);

        if (links.Count == 0)
        {
            return;
        }

        List<long> companyIds = [.. links.Select(x => x.CompanyId).Distinct()];
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();
        List<Company> companyEntities = await companies
            .Where(x => companyIds.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ToListAsync(cancellationToken);

        Dictionary<long, CompanyDto?> companyCache = [];
        foreach (Company company in companyEntities)
        {
            companyCache[company.Id] = await _companyQueryService.GetByIdAsync(company.Id, cancellationToken);
        }

        Dictionary<long, List<CompanyDto>> grouped = [];
        foreach (SpuCompany link in links)
        {
            if (!companyCache.TryGetValue(link.CompanyId, out CompanyDto? companyDto) || companyDto is null)
            {
                continue;
            }

            if (!grouped.TryGetValue(link.SpuId, out List<CompanyDto>? list))
            {
                list = [];
                grouped[link.SpuId] = list;
            }

            if (list.All(x => x.Id != companyDto.Id))
            {
                list.Add(companyDto);
            }
        }

        foreach (SpuDto dto in dtos)
        {
            dto.Companies = grouped.TryGetValue(dto.Id, out List<CompanyDto>? list)
                ? [.. list.OrderByDescending(x => x.CreationTime)]
                : [];
        }
    }
}
