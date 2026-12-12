using MXERP.Application.Abstractions.Integration.Mddb;
using Snow.Json;

namespace MXERP.Infrastructure.Core.Integration.Mddb;

/// <summary>
/// MDDB 65102 客户端实现(基地址取 HttpClient:Clients:Mddb65102)。
/// </summary>
public sealed class Mddb65102Client : MddbClient, IMddb65102Client
{
    /// <summary>
    /// 构造器
    /// </summary>
    public Mddb65102Client(HttpClient httpClient, IJsonSerializer jsonSerializer)
        : base(httpClient, jsonSerializer)
    {
    }
}
