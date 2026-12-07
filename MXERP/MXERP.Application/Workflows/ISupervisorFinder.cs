using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MXERP.Application.Workflows;

/// <summary>
/// 直接上级计算(对应 Java SupervisorFinder)
/// </summary>
public interface ISupervisorFinder
{
    /// <summary>
    /// 计算用户的直接上级
    /// </summary>
    /// <param name="userId">用户Id</param>
    /// <param name="departmentId">部门Id, 为空时取用户所有岗位</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>上级用户Id列表(已去重)</returns>
    Task<List<long>> FindSupervisorsAsync(long userId, long? departmentId, CancellationToken cancellationToken = default);
}
