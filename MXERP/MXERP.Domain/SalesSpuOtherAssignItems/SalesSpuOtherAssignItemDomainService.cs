using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Warehouses;

namespace MXERP.Domain.SalesSpuOtherAssignItems;

/// <summary>
/// 销售产品其他分配项领域服务
/// </summary>
[ScopedService]
public class SalesSpuOtherAssignItemDomainService
{
    private readonly SalesSpuOtherAssignItemFactory _salesSpuOtherAssignItemFactory;
    private readonly ISalesSpuOtherAssignItemRepository _salesSpuOtherAssignItemRepository;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly ISpuRepository _spuRepository;
    private readonly IWarehouseRepository _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuOtherAssignItemFactory">销售产品其他分配项工厂</param>
    /// <param name="salesSpuOtherAssignItemRepository">销售产品其他分配项仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    public SalesSpuOtherAssignItemDomainService(SalesSpuOtherAssignItemFactory salesSpuOtherAssignItemFactory, ISalesSpuOtherAssignItemRepository salesSpuOtherAssignItemRepository, ISalesSpuRepository salesSpuRepository, ICompanyRepository companyRepository, ISpuRepository spuRepository, IWarehouseRepository warehouseRepository)
    {
        _salesSpuOtherAssignItemFactory = salesSpuOtherAssignItemFactory;
        _salesSpuOtherAssignItemRepository = salesSpuOtherAssignItemRepository;
        _salesSpuRepository = salesSpuRepository;
        _companyRepository = companyRepository;
        _spuRepository = spuRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <summary>
    /// 修改销售产品其他分配项(按Id查询后修改)
    /// </summary>
    /// <param name="id">销售产品其他分配项Id</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="coating">焗色</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品其他分配项聚合</returns>
    public async Task<SalesSpuOtherAssignItem> ModifyAsync(long id, long salesSpuId, string coating, long spuId, long warehouseId, CancellationToken cancellationToken = default)
    {
        SalesSpuOtherAssignItem? model = await _salesSpuOtherAssignItemRepository.FindAsync(id, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException("销售产品其他分配项不存在!");
        }

        await ModifyAsync(model, salesSpuId, coating, spuId, warehouseId, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改销售产品其他分配项(使用已有聚合)
    /// </summary>
    /// <param name="model">销售产品其他分配项聚合</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="coating">焗色</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(SalesSpuOtherAssignItem model, long salesSpuId, string coating, long spuId, long warehouseId, CancellationToken cancellationToken = default)
    {
        if (await _salesSpuOtherAssignItemRepository.IsExistBySalesSpuIdAndCoatingExcludeIdAsync(salesSpuId, coating, model.Id, cancellationToken))
        {
            throw new UserFriendlyException("销售产品其他分配项已存在");
        }

        model.Modify(salesSpuId, coating, spuId, warehouseId);
    }

    /// <summary>
    /// 导入生成(存在则修改, 不存在则创建)
    /// </summary>
    /// <param name="companyCode">公司代码</param>
    /// <param name="salesCode">销售产品代码</param>
    /// <param name="coating">焗色</param>
    /// <param name="spuCode">产品代码</param>
    /// <param name="warehouseCode">仓库代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品其他分配项聚合</returns>
    public async Task<SalesSpuOtherAssignItem> ImportGenerateAsync(string companyCode, string salesCode, string coating, string spuCode, string warehouseCode, CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();

        Company? company = await _companyRepository.GetByCodeAsync(companyCode, cancellationToken);
        SalesSpu? salesSpu = null;
        if (company == null)
        {
            errors.Add("公司" + companyCode + "不存在");
        }
        else
        {
            salesSpu = await _salesSpuRepository.GetByProductTypeAndCustomerGroupIdAndCodeAsync(nameof(ProductTypeEnum.EndProduct), company.Id, salesCode, cancellationToken);
            if (salesSpu == null)
            {
                errors.Add("销售产品" + salesCode + "不存在");
            }
        }

        Spu? spu = await _spuRepository.GetByProductTypeAndCodeAsync(nameof(ProductTypeEnum.EndProduct), spuCode, cancellationToken);
        if (spu == null)
        {
            errors.Add("产品" + spuCode + "不存在");
        }

        Warehouse? warehouse = await _warehouseRepository.GetByCodeAsync(warehouseCode, cancellationToken);
        if (warehouse == null)
        {
            errors.Add("仓库" + warehouseCode + "不存在");
        }

        if (errors.Count > 0)
        {
            throw new UserFriendlyException(string.Join(",", errors));
        }

        SalesSpuOtherAssignItem? model = await _salesSpuOtherAssignItemRepository.GetBySalesSpuIdAndCoatingAsync(salesSpu!.Id, coating, cancellationToken);
        if (model == null)
        {
            model = await _salesSpuOtherAssignItemFactory.GenerateAsync(salesSpu.Id, coating, spu!.Id, warehouse!.Id, cancellationToken);
        }
        else
        {
            await ModifyAsync(model, salesSpu.Id, coating, spu!.Id, warehouse!.Id, cancellationToken);
        }

        return model;
    }
}
