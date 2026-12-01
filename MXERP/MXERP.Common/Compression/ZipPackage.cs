using System.Text;
using ICSharpCode.SharpZipLib.Zip;

namespace MXERP.Common.Compression;

/// <summary>
/// zip 打包器: 用 ICSharpCode.SharpZipLib 把多个条目写进内存 zip
/// </summary>
/// <remarks>
/// <para>对应 Java 侧 ZipOutputStream 的用法, 替代 System.IO.Compression.ZipArchive。</para>
/// <para>条目名按 UTF-8 写入并置 Unicode 标志, 中文文件名在各解压工具里都不乱码。</para>
/// <para>先调 <see cref="ToArray"/> 取字节再释放; 直接释放也会正常写完中央目录。</para>
/// </remarks>
public sealed class ZipPackage : IDisposable
{
    /// <summary>
    /// 压缩级别: 0-9, 6 与 Java ZipOutputStream 的默认级别一致
    /// </summary>
    private const int CompressionLevel = 6;

    private readonly MemoryStream _buffer = new();
    private readonly ZipOutputStream _output;

    private bool _finished;
    private bool _disposed;

    /// <summary>
    /// 构造器
    /// </summary>
    public ZipPackage()
    {
        // IsStreamOwner = false: 关闭 zip 时不要把 MemoryStream 一起关掉, 之后还要 ToArray
        _output = new ZipOutputStream(_buffer, StringCodec.FromEncoding(Encoding.UTF8))
        {
            IsStreamOwner = false,
        };
        _output.SetLevel(CompressionLevel);
    }

    /// <summary>
    /// 追加一个条目
    /// </summary>
    /// <param name="entryName">条目名, 可带目录前缀, 如 仓库代码/产品代码.xlsx</param>
    /// <param name="content">条目内容</param>
    public void AddEntry(string entryName, byte[] content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entryName);
        ArgumentNullException.ThrowIfNull(content);

        _output.PutNextEntry(CreateEntry(entryName));
        _output.Write(content, 0, content.Length);
        _output.CloseEntry();
    }

    /// <summary>
    /// 追加一个条目(异步)
    /// </summary>
    /// <param name="entryName">条目名, 可带目录前缀, 如 仓库代码/产品代码.xlsx</param>
    /// <param name="content">条目内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task AddEntryAsync(string entryName, byte[] content, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entryName);
        ArgumentNullException.ThrowIfNull(content);

        await _output.PutNextEntryAsync(CreateEntry(entryName), cancellationToken);
        await _output.WriteAsync(content.AsMemory(), cancellationToken);
        await _output.CloseEntryAsync(cancellationToken);
    }

    /// <summary>
    /// 收尾并取出 zip 字节
    /// </summary>
    /// <returns>zip 字节流</returns>
    public byte[] ToArray()
    {
        Finish();
        return _buffer.ToArray();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Finish();
        _output.Dispose();
        _buffer.Dispose();
        _disposed = true;
    }

    /// <summary>
    /// 建条目: Unicode 标志打开, 条目名按 UTF-8 落盘
    /// </summary>
    /// <param name="entryName">条目名</param>
    /// <returns>zip 条目</returns>
    private static ZipEntry CreateEntry(string entryName)
    {
        return new ZipEntry(entryName)
        {
            IsUnicodeText = true,
        };
    }

    /// <summary>
    /// 写中央目录收尾(幂等)
    /// </summary>
    private void Finish()
    {
        if (_finished)
        {
            return;
        }

        _output.Finish();
        _output.Flush();
        _finished = true;
    }
}
