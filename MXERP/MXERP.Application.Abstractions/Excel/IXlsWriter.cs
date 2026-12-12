using System.Data;

namespace MXERP.Application.Abstractions.Excel;

/// <summary>
/// 将 DataTable 写为 BIFF8 .xls 字节
/// </summary>
public interface IXlsWriter
{
    /// <summary>
    /// 写出 Microsoft Excel(.xls) 字节
    /// </summary>
    byte[] Write(DataTable table);
}
