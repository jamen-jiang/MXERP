using MXERP.Domain.SpuCompanies;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.EventBus;

namespace MXERP.Application.SpuCompanies.Events;

/// <summary>
/// 产品公司关联事件处理器: 产品保存后重建产品与公司的关联
/// </summary>
/// <remarks>
/// 对应 Java 侧 Spu_CompanyEventHandler 的 on(SpuSavedEvent)。
/// 领域服务已经把"该删的"和"该加的"算好, 这里只负责落库。
/// </remarks>
[TransientService]
public sealed class SpuCompanyEventHandler : IEventHandler<SpuSavedEvent>
{
    private readonly ISpuCompanyDomainService _spuCompanyDomainService;
    private readonly ISpuCompanyRepository _spuCompanyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuCompanyDomainService">产品公司关联领域服务</param>
    /// <param name="spuCompanyRepository">产品公司关联仓储</param>
    public SpuCompanyEventHandler(ISpuCompanyDomainService spuCompanyDomainService, ISpuCompanyRepository spuCompanyRepository)
    {
        _spuCompanyDomainService = spuCompanyDomainService;
        _spuCompanyRepository = spuCompanyRepository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(SpuSavedEvent @event, CancellationToken cancellationToken = default)
    {
        long spuId = @event.AggregateRoot.Id;

        SpuCompanyGenerateResult result = await _spuCompanyDomainService.CreateAsync(spuId, @event.CompanyIds, cancellationToken);

        if (result.AddedSpuCompanies.Count > 0)
        {
            await _spuCompanyRepository.InsertManyAsync(result.AddedSpuCompanies, autoSave: true, cancellationToken);
        }

        if (result.RemovedSpuCompanies.Count > 0)
        {
            await _spuCompanyRepository.UpdateManyAsync(result.RemovedSpuCompanies, autoSave: true, cancellationToken);
        }
    }
}
