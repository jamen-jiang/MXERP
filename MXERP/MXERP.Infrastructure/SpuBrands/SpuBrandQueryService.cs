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
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new SpuBrandDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Remark = x.Remark,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpuBrandDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SpuBrand
            .AsNoTracking()
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .Select(x => new SpuBrandDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Remark = x.Remark,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime
            })
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuBrandDto>> GetPageAsync(GetPageSpuBrandsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SpuBrand> queryable = _context.SpuBrand;
        queryable = queryable.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Code))
        {
            string code = query.Code;
            queryable = queryable.Where(x => x.Code.Contains(code));
        }

        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            string name = query.Name;
            queryable = queryable.Where(x => x.Name.Contains(name));
        }

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<SpuBrandDto> items = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .Select(x => new SpuBrandDto
            {
                Id = x.Id,
                Code = x.Code,
                Name = x.Name,
                Remark = x.Remark,
                CreatorId = x.CreatorId,
                Creator = x.Creator,
                CreationTime = x.CreationTime,
                LastModifierId = x.LastModifierId,
                LastModifier = x.LastModifier,
                LastModificationTime = x.LastModificationTime
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuBrandDto>(totalCount, items);
    }
}