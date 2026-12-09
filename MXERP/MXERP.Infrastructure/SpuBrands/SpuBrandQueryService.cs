using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuBrands.Queries;
using MXERP.Domain.SpuBrands;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SpuBrands;

/// <summary>
/// 产品品牌查询服务实现
/// </summary>
[ScopedService]
public sealed class SpuBrandQueryService : ISpuBrandQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public SpuBrandQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<SpuBrandDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.SpuBrand
            .Where(x => x.Id == id)
            .ProjectToType<SpuBrandDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpuBrandDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SpuBrand
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .ProjectToType<SpuBrandDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuBrandDto>> GetPageAsync(GetPageSpuBrandsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SpuBrand> queryable = _context.SpuBrand;

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Code), x => x.Code.Contains(query.Code!));

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.Name), x => x.Name.Contains(query.Name!));

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<SpuBrandDto> items = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .ProjectToType<SpuBrandDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuBrandDto>(totalCount, items);
    }
}
