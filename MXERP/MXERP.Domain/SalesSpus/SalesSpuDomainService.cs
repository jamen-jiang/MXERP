using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;
using MXERP.Domain.Attachments;
using MXERP.Domain.Attributes;

namespace MXERP.Domain.SalesSpus;

/// <summary>
/// 销售产品领域服务
/// </summary>
[ScopedService]
public class SalesSpuDomainService
{
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly IAttributeRepository _attributeRepository;
    private readonly IAttachmentRepository _attachmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="attributeRepository">属性仓储</param>
    /// <param name="attachmentRepository">附件仓储</param>
    public SalesSpuDomainService(ISalesSpuRepository salesSpuRepository, IAttributeRepository attributeRepository, IAttachmentRepository attachmentRepository)
    {
        _salesSpuRepository = salesSpuRepository;
        _attributeRepository = attributeRepository;
        _attachmentRepository = attachmentRepository;
    }

    /// <summary>
    /// 创建销售产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="name">销售产品名称</param>
    /// <param name="description">销售产品描述</param>
    /// <param name="bulkOrderPacketInfo">批量订单包装信息</param>
    /// <param name="retailOrderPacketInfo">散镜订单包装信息</param>
    /// <param name="attributes">属性值</param>
    /// <param name="attachmentIds">附件Id集合</param>
    /// <param name="markingAttachmentIds">打标附件Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品聚合</returns>
    public async Task<SalesSpu> CreateAsync(string productType, long customerGroupId, string code, string name, string? description, string? bulkOrderPacketInfo, string? retailOrderPacketInfo, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? attachmentIds, IReadOnlyCollection<long>? markingAttachmentIds, CancellationToken cancellationToken = default)
    {
        if (await _salesSpuRepository.IsExistByProductTypeAndCustomerGroupIdAndCodeExcludeIdAsync(productType, customerGroupId, code, null, cancellationToken))
        {
            throw new UserFriendlyException($"销售产品代码{code}已存在!");
        }

        await ValidateAttributesAsync(productType, attributes, cancellationToken);
        return new SalesSpu(productType, customerGroupId, code, name, description, bulkOrderPacketInfo, retailOrderPacketInfo, attributes, attachmentIds, markingAttachmentIds);
    }

    /// <summary>
    /// 导入生成(存在则修改, 不存在则新建)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="name">销售产品名称</param>
    /// <param name="description">销售产品描述</param>
    /// <param name="bulkOrderPacketInfo">批量订单包装信息</param>
    /// <param name="retailOrderPacketInfo">散镜订单包装信息</param>
    /// <param name="attributes">属性值</param>
    /// <param name="workStepIds">工序Id列表</param>
    /// <param name="salesSpuAssignItems">分配项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品聚合</returns>
    public async Task<SalesSpu> ImportGenerateAsync(string productType, long customerGroupId, string code, string name, string? description, string? bulkOrderPacketInfo, string? retailOrderPacketInfo, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? workStepIds, IReadOnlyCollection<SalesSpuAssignItemData>? salesSpuAssignItems, CancellationToken cancellationToken = default)
    {
        List<long> finalWorkStepIds = workStepIds == null ? new List<long>() : workStepIds.ToList();
        List<SalesSpuAssignItemData> finalAssignItems = salesSpuAssignItems == null ? new List<SalesSpuAssignItemData>() : salesSpuAssignItems.ToList();

        SalesSpu? model = await _salesSpuRepository.GetByProductTypeAndCustomerGroupIdAndCodeAsync(productType, customerGroupId, code, cancellationToken);
        if (model == null)
        {
            model = await CreateAsync(productType, customerGroupId, code, name, description, bulkOrderPacketInfo, retailOrderPacketInfo, attributes, null, null, cancellationToken);
        }
        else
        {
            // 子集合同步需要加载分配项/工序/路线, FindAsync 不会 Include
            model = await _salesSpuRepository.GetWithDetailsAsync(model.Id, cancellationToken) ?? model;

            List<Attachment> attachments = await _attachmentRepository.GetByOwnerTypeAndOwnerIdAsync(nameof(AttachmentOwnerTypeEnum.SalesLens), model.Id, cancellationToken);
            List<Attachment> markingAttachments = await _attachmentRepository.GetByOwnerTypeAndOwnerIdAsync(nameof(AttachmentOwnerTypeEnum.SalesLensMarking), model.Id, cancellationToken);
            await ModifyAsync(model, code, name, description, bulkOrderPacketInfo, retailOrderPacketInfo, attributes, attachments.Select(x => x.Id).ToList(), markingAttachments.Select(x => x.Id).ToList(), cancellationToken);
        }

        await SyncAssignItemsAsync(model, finalAssignItems, cancellationToken);
        await SyncWorkStepsAsync(model, finalWorkStepIds, cancellationToken);

        return model;
    }

    /// <summary>
    /// 修改(按Id查询后修改)
    /// </summary>
    /// <param name="id">销售产品Id</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="name">销售产品名称</param>
    /// <param name="description">销售产品描述</param>
    /// <param name="bulkOrderPacketInfo">批量订单包装信息</param>
    /// <param name="retailOrderPacketInfo">散镜订单包装信息</param>
    /// <param name="attributes">属性值</param>
    /// <param name="attachmentIds">附件Id集合</param>
    /// <param name="markingAttachmentIds">打标附件Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品聚合</returns>
    public async Task<SalesSpu> ModifyAsync(long id, string code, string name, string? description, string? bulkOrderPacketInfo, string? retailOrderPacketInfo, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? attachmentIds, IReadOnlyCollection<long>? markingAttachmentIds, CancellationToken cancellationToken = default)
    {
        SalesSpu? model = await _salesSpuRepository.GetWithDetailsAsync(id, cancellationToken);
        if (model == null)
        {
            throw new UserFriendlyException("销售产品不存在!");
        }

        await ModifyAsync(model, code, name, description, bulkOrderPacketInfo, retailOrderPacketInfo, attributes, attachmentIds, markingAttachmentIds, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改(使用已有聚合)
    /// </summary>
    /// <param name="model">销售产品聚合</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="name">销售产品名称</param>
    /// <param name="description">销售产品描述</param>
    /// <param name="bulkOrderPacketInfo">批量订单包装信息</param>
    /// <param name="retailOrderPacketInfo">散镜订单包装信息</param>
    /// <param name="attributes">属性值</param>
    /// <param name="attachmentIds">附件Id集合</param>
    /// <param name="markingAttachmentIds">打标附件Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ModifyAsync(SalesSpu model, string code, string name, string? description, string? bulkOrderPacketInfo, string? retailOrderPacketInfo, SortedDictionary<string, object?>? attributes, IReadOnlyCollection<long>? attachmentIds, IReadOnlyCollection<long>? markingAttachmentIds, CancellationToken cancellationToken = default)
    {
        if (await _salesSpuRepository.IsExistByProductTypeAndCustomerGroupIdAndCodeExcludeIdAsync(model.ProductType, model.CustomerGroupId, code, model.Id, cancellationToken))
        {
            throw new UserFriendlyException($"销售产品代码{code}已存在!");
        }

        await ValidateAttributesAsync(model.ProductType, attributes, cancellationToken);
        model.Modify(code, name, description, bulkOrderPacketInfo, retailOrderPacketInfo, attributes, attachmentIds, markingAttachmentIds);
    }

    /// <summary>
    /// 同步分配项列表(输入里有则更新/新增, 没有则标记删除)
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="salesSpuAssignItems">分配项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task SyncAssignItemsAsync(SalesSpu salesSpu, IReadOnlyCollection<SalesSpuAssignItemData>? salesSpuAssignItems, CancellationToken cancellationToken = default)
    {
        List<SalesSpuAssignItemData> inputs = salesSpuAssignItems == null ? new List<SalesSpuAssignItemData>() : salesSpuAssignItems.ToList();

        HashSet<(long?, long?)> keys = [];
        foreach (SalesSpuAssignItemData data in inputs)
        {
            if (!keys.Add((data.SpuId, data.WarehouseId)))
            {
                throw new UserFriendlyException($"分配项 {data.SpuId} 仓库 {data.WarehouseId} 已存在!");
            }
        }

        IEnumerable<SalesSpuAssignItem> toRemoves = salesSpu.SalesSpuAssignItems.Where(a => !keys.Contains((a.SpuId, a.WarehouseId)));
        foreach (SalesSpuAssignItem item in toRemoves)
        {
            salesSpu.DeleteAssignItem(item.Id);
        }

        Dictionary<(long?, long?), long> existingDict = salesSpu.SalesSpuAssignItems
            .GroupBy(x => ((long?)x.SpuId, (long?)x.WarehouseId))
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (SalesSpuAssignItemData item in inputs)
        {
            if (existingDict.TryGetValue((item.SpuId, item.WarehouseId), out long id))
            {
                salesSpu.ModifyAssignItem(id, item.SpuId ?? 0, item.WarehouseId ?? 0, item.Sequence ?? 0, item.IsPriorityCustomized);
            }
            else
            {
                salesSpu.AddAssignItem(item.SpuId ?? 0, item.WarehouseId ?? 0, item.Sequence ?? 0, item.IsPriorityCustomized);
            }
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// 同步工序列表(输入里有则保留, 没有则标记删除)
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="workStepIds">工序Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task SyncWorkStepsAsync(SalesSpu salesSpu, IReadOnlyCollection<long>? workStepIds, CancellationToken cancellationToken = default)
    {
        List<long> inputs = workStepIds == null ? new List<long>() : workStepIds.ToList();

        HashSet<long> inputSet = inputs.ToHashSet();
        if (inputSet.Count != inputs.Count)
        {
            throw new UserFriendlyException("工序Id重复!");
        }

        IEnumerable<SalesSpuWorkStep> toRemoves = salesSpu.SalesSpuWorkSteps.Where(a => !inputSet.Contains(a.WorkStepId));
        foreach (SalesSpuWorkStep item in toRemoves)
        {
            salesSpu.DeleteWorkStep(item.Id);
        }

        HashSet<long> existingWorkStepIds = salesSpu.SalesSpuWorkSteps.Select(x => x.WorkStepId).ToHashSet();
        foreach (long workStepId in inputs)
        {
            if (!existingWorkStepIds.Contains(workStepId))
            {
                salesSpu.AddWorkStep(workStepId);
            }
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// 同步路线列表(按产品Id业务标识匹配)
    /// </summary>
    /// <param name="salesSpu">销售产品</param>
    /// <param name="salesSpuRoutings">路线列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task SyncRoutingsAsync(SalesSpu salesSpu, IReadOnlyCollection<SalesSpuRoutingData>? salesSpuRoutings, CancellationToken cancellationToken = default)
    {
        List<SalesSpuRoutingData> inputs = salesSpuRoutings == null ? new List<SalesSpuRoutingData>() : salesSpuRoutings.ToList();

        HashSet<long> spuIds = [];
        foreach (SalesSpuRoutingData data in inputs)
        {
            if (data.SpuId is not null && !spuIds.Add(data.SpuId.Value))
            {
                throw new UserFriendlyException($"路线产品 {data.SpuId} 已存在!");
            }
        }

        IEnumerable<SalesSpuRouting> toRemoves = salesSpu.SalesSpuRoutings.Where(a => !spuIds.Contains(a.SpuId));
        foreach (SalesSpuRouting item in toRemoves)
        {
            salesSpu.DeleteRouting(item.Id);
        }

        Dictionary<long, long> existingDict = salesSpu.SalesSpuRoutings
            .GroupBy(x => x.SpuId)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (SalesSpuRoutingData item in inputs)
        {
            if (item.SpuId == null)
            {
                continue;
            }

            if (existingDict.TryGetValue(item.SpuId.Value, out long id))
            {
                salesSpu.ModifyRouting(id, item.RoutingId ?? 0);
            }
            else
            {
                salesSpu.AddRouting(item.SpuId.Value, item.RoutingId ?? 0);
            }
        }

        await Task.CompletedTask;
    }

    /// <summary>
    /// 校验属性存在性
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="attributes">属性值</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task ValidateAttributesAsync(string productType, SortedDictionary<string, object?>? attributes, CancellationToken cancellationToken)
    {
        if (attributes == null)
        {
            return;
        }

        foreach (string attributeCode in attributes.Keys)
        {
            if (!await _attributeRepository.IsExistByProductTypeAndEntityTypeAndCodeExcludeIdAsync(productType, nameof(EntityTypeEnum.SalesSpu), attributeCode, null, cancellationToken))
            {
                throw new UserFriendlyException($"属性{attributeCode}:不存在!");
            }
        }
    }
}
