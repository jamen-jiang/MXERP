namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// MDDB 65127 客户端(对应 Java 侧 <c>Mddb65127HttpHttpApi</c>)
/// <para>Java 侧该分组没有特有方法, 全部继承自 <see cref="IMddbClient"/>; 保留独立类型是为了按分组配置地址与超时。</para>
/// </summary>
public interface IMddb65127Client : IMddbClient
{
}
