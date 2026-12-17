using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.Attributes;

/// <summary>
/// 属性领域服务, 负责属性子实体同步
/// </summary>
[ScopedService]
public class AttributeDomainService
{
    /// <summary>
    /// 同步属性项列表(按Value匹配: 删除不在输入中的、更新已存在的、添加新的)
    /// </summary>
    /// <param name="attribute">属性聚合</param>
    /// <param name="attributeItems">目标属性项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncAttributeItemsAsync(Attribute attribute, IReadOnlyCollection<AttributeItemData>? attributeItems, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<AttributeItemData> target = attributeItems ?? Array.Empty<AttributeItemData>();

        HashSet<string> values = new(StringComparer.Ordinal);
        foreach (AttributeItemData data in target)
        {
            if (!values.Add(data.Value))
            {
                throw new UserFriendlyException($"属性值 {data.Value} 已存在!");
            }
        }

        IEnumerable<AttributeItem> toRemoves = attribute.AttributeItems.Where(i => !values.Contains(i.Value));
        foreach (AttributeItem item in toRemoves)
        {
            attribute.DeleteItem(item.Id);
        }

        Dictionary<string, long> existingDict = attribute.AttributeItems
            .Where(i => !i.IsDeleted)
            .GroupBy(i => i.Value)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (AttributeItemData item in target)
        {
            long? id = existingDict.TryGetValue(item.Value, out long existingId) ? existingId : null;
            if (id != null)
            {
                attribute.ModifyItem(id.Value, item.Name, item.IsDefault, item.Sort);
            }
            else
            {
                attribute.AddItem(item.Value, item.Name, item.IsDefault, item.Sort);
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 同步属性校验规则列表(按Expression匹配: 删除不在输入中的、更新已存在的、添加新的)
    /// </summary>
    /// <param name="attribute">属性聚合</param>
    /// <param name="attributeValidateRules">目标校验规则列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncAttributeValidateRulesAsync(Attribute attribute, IReadOnlyCollection<AttributeValidateRuleData>? attributeValidateRules, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<AttributeValidateRuleData> target = attributeValidateRules ?? Array.Empty<AttributeValidateRuleData>();

        HashSet<string> expressions = new(StringComparer.Ordinal);
        foreach (AttributeValidateRuleData data in target)
        {
            if (!expressions.Add(data.Expression))
            {
                throw new UserFriendlyException($"校验规则 {data.Expression} 已存在!");
            }
        }

        IEnumerable<AttributeValidateRule> toRemoves = attribute.AttributeValidateRules.Where(r => !expressions.Contains(r.Expression));
        foreach (AttributeValidateRule rule in toRemoves)
        {
            attribute.DeleteValidateRule(rule.Id);
        }

        Dictionary<string, long> existingDict = attribute.AttributeValidateRules
            .Where(r => !r.IsDeleted)
            .GroupBy(r => r.Expression)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (AttributeValidateRuleData item in target)
        {
            long? id = existingDict.TryGetValue(item.Expression, out long existingId) ? existingId : null;
            if (id != null)
            {
                attribute.ModifyValidateRule(id.Value, item.Expression, item.ErrorMessage, item.Sort);
            }
            else
            {
                attribute.AddValidateRule(item.Expression, item.ErrorMessage, item.Sort);
            }
        }

        return Task.CompletedTask;
    }
}
