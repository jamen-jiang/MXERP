using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Spus.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Attachments;
using MXERP.Domain.Companies;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuCompanies;
using MXERP.Infrastructure.EFCore;

using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.Spus;

/// <summary>
/// 产品查询服务实现: 对应 Java 侧 SpuQueryServiceImpl + SpuQueryMapper.xml
/// <para>供应商/品牌/币种/单位/税率从 <see cref="SpuView"/> 直接投影。</para>
/// <para>附件Id与公司列表由查询服务按产品Id批量回填, 对应 Java MyBatis 的嵌套 select。</para>
/// <para>属性过滤沿用 Java 的 JSON_VALUE 动态拼接: 键名先过白名单正则, 值走参数化。</para>
/// </summary>
[ScopedService]
public sealed class SpuQueryService : ISpuQueryService
{
    /// <summary>
    /// 属性键名白名单, 防止拼接到 JSON_VALUE 路径时被注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

    private readonly MXERPReadOnlyDbContext _context;
    private readonly ICompanyQueryService _companyQueryService;
    private readonly IAttachmentQueryService _attachmentQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="companyQueryService">公司查询服务: 公司列表要求带币种代码与联系人, 直接复用</param>
    /// <param name="attachmentQueryService">附件查询服务</param>
    /// <param name="context">只读数据库上下文</param>
    public SpuQueryService(
        MXERPReadOnlyDbContext context,
        ICompanyQueryService companyQueryService,
        IAttachmentQueryService attachmentQueryService)
    {
        _context = context;
        _companyQueryService = companyQueryService;
        _attachmentQueryService = attachmentQueryService;
    }

    /// <inheritdoc />
    public async Task<SpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        SpuDto? dto = await _context.SpuView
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

        List<long> ids = query.ParseIds();
        List<string> codes = query.ParseCodes();

        IQueryable<SpuView> queryable = _context.SpuView.Where(x => x.Spu.ProductType == query.ProductType);

        bool hasIds = ids.Count > 0;
        bool hasCodes = codes.Count > 0;
        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Code), x => x.Spu.Code.Contains(query.Code!)
            || (hasIds && ids.Contains(x.Spu.Id))
            || (hasCodes && codes.Contains(x.Spu.Code)));

        List<SpuDto> dtos = await queryable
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

        IQueryable<SpuView> queryable = BuildQueryAsync(query.Attributes);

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
    /// 构造产品视图查询: 有属性过滤时追加 JSON_VALUE 条件
    /// </summary>
    /// <param name="attributes">属性过滤条件, 为空表示不过滤</param>
    /// <returns>可继续拼接的查询</returns>
    private IQueryable<SpuView> BuildQueryAsync(Dictionary<string, string?>? attributes)
    {
        IQueryable<SpuView> queryable = _context.SpuView;

        if (attributes is null || attributes.Count == 0)
        {
            return queryable;
        }

        foreach (KeyValuePair<string, string?> pair in attributes)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || !AttributeKeyPattern.IsMatch(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
            {
                continue;
            }

            string path = "$." + pair.Key;
            string value = pair.Value!;
            queryable = queryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x.Spu, "Attributes"), path) == value);
        }

        return queryable;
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

        IQueryable<SpuCompany> spuCompanies = _context.SpuCompany;
        List<SpuCompany> links = await spuCompanies
            .Where(x => spuIds.Contains(x.SpuId))
            .ToListAsync(cancellationToken);

        if (links.Count == 0)
        {
            return;
        }

        List<long> companyIds = [.. links.Select(x => x.CompanyId).Distinct()];
        IQueryable<Company> companies = _context.Company;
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
