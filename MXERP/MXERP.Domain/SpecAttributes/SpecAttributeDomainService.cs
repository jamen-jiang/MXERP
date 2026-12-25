using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.SpecAttributes;

/// <summary>
/// 属性领域服务, 负责属性子实体同步
/// </summary>
[ScopedService]
public class SpecAttributeDomainService
{
    /// <summary>
    /// 同步属性项列表(按Value匹配: 删除不在输入中的、更新已存在的、添加新的)
    /// </summary>
    /// <param name="attribute">属性聚合</param>
    /// <param name="attributeItems">目标属性项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task SyncSpecAttributeItemsAsync(SpecAttribute attribute, IReadOnlyCollection<SpecAttributeItemData>? attributeItems, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<SpecAttributeItemData> target = attributeItems ?? Array.Empty<SpecAttributeItemData>();

        HashSet<string> values = new(StringComparer.Ordinal);
        foreach (SpecAttributeItemData data in target)
        {
            if (!values.Add(data.Value))
            {
                throw new UserFriendlyException($"属性值 {data.Value} 已存在!");
            }
        }

        IEnumerable<SpecAttributeItem> toRemoves = attribute.SpecAttributeItems.Where(i => !values.Contains(i.Value));
        foreach (SpecAttributeItem item in toRemoves)
        {
            attribute.DeleteItem(item.Id);
        }

        Dictionary<string, long> existingDict = attribute.SpecAttributeItems
            .Where(i => !i.IsDeleted)
            .GroupBy(i => i.Value)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (SpecAttributeItemData item in target)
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
    public Task SyncSpecAttributeValidateRulesAsync(SpecAttribute attribute, IReadOnlyCollection<SpecAttributeValidateRuleData>? attributeValidateRules, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<SpecAttributeValidateRuleData> target = attributeValidateRules ?? Array.Empty<SpecAttributeValidateRuleData>();

        HashSet<string> expressions = new(StringComparer.Ordinal);
        foreach (SpecAttributeValidateRuleData data in target)
        {
            if (!expressions.Add(data.Expression))
            {
                throw new UserFriendlyException($"校验规则 {data.Expression} 已存在!");
            }
        }

        IEnumerable<SpecAttributeValidateRule> toRemoves = attribute.SpecAttributeValidateRules.Where(r => !expressions.Contains(r.Expression));
        foreach (SpecAttributeValidateRule rule in toRemoves)
        {
            attribute.DeleteValidateRule(rule.Id);
        }

        Dictionary<string, long> existingDict = attribute.SpecAttributeValidateRules
            .Where(r => !r.IsDeleted)
            .GroupBy(r => r.Expression)
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (SpecAttributeValidateRuleData item in target)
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
