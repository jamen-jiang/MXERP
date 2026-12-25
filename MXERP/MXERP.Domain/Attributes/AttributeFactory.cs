using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Attributes;

/// <summary>
/// 属性工厂, 负责创建属性
/// </summary>
[ScopedService]
public class AttributeFactory
{
    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储</param>
    public AttributeFactory(IAttributeRepository attributeRepository)
    {
        _attributeRepository = attributeRepository;
    }

    /// <summary>
    /// 创建属性
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="entityType">实体类型</param>
    /// <param name="code">属性代码</param>
    /// <param name="name">属性名称</param>
    /// <param name="inputType">输入类型</param>
    /// <param name="dataType">数据类型</param>
    /// <param name="isRequired">是否必填</param>
    /// <param name="isFilter">是否用于筛选</param>
    /// <param name="sort">排序</param>
    /// <param name="remark">备注</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性聚合</returns>
    public async Task<Attribute> CreateAsync(string productType, string entityType, string code, string name, string inputType, string dataType, bool isRequired, bool isFilter, int? sort, string? remark, CancellationToken cancellationToken = default)
    {
        if (await _attributeRepository.IsExistByProductTypeAndEntityTypeAndCodeExcludeIdAsync(productType, entityType, code, null, cancellationToken))
        {
            throw new UserFriendlyException($"产品类型{productType}、实体类型{entityType}下属性代码{code}已存在!");
        }

        return new Attribute(productType, entityType, code, name, inputType, dataType, isRequired, isFilter, sort, remark);
    }
}
