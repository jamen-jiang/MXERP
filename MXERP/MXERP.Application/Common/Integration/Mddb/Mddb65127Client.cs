using Snow.Http.Client;
using Snow.Json;

namespace MXERP.Application.Common.Integration.Mddb;

/// <summary>
/// MDDB 65127 客户端实现(基地址取 HttpClient:Clients:Mddb65127)。
/// </summary>
public sealed class Mddb65127Client : MddbClient, IMddb65127Client
{
    /// <summary>
    /// 构造器
    /// </summary>
    public Mddb65127Client(HttpClient httpClient, IJsonSerializer jsonSerializer)
        : base(httpClient, jsonSerializer)
    {
    }
}
