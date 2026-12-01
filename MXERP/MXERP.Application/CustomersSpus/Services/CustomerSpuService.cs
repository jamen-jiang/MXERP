using System.Text;
using MXERP.Application.CustomersSpus.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Services;

/// <summary>
/// 客人产品导入编排: 与 Java 侧 CustomerSpuService 一致 —— 逐行下发导入命令, 最后把整份明细抛成提示
/// <para>Java 侧在「产品不存在」等分支 continue 时不递增行号, 这里用 for 循环的 index 统一推算行号, 保证每行都递增。</para>
/// </summary>
[ScopedService]
public sealed class CustomerSpuService
{
    /// <summary>
    /// 导入模板的表头行数: 第一行标题, 第二行列名
    /// </summary>
    public const int HeaderRowCount = 2;

    /// <summary>
    /// 第一条数据在 Excel 里的行号(1 起算, 便于给用户报「第N行」)
    /// </summary>
    public const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public CustomerSpuService(ICommandBus commandBus, IExcelAccessor excelAccessor)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="productType">产品类型(模板里没有这一列, 由请求参数传入)</param>
    /// <param name="stream">上传的文件内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>表示导入过程的任务</returns>
    public async Task ImportFileAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productType))
        {
            throw new ApiException("产品类型不能为空!");
        }

        List<CustomerSpuImportFormat> rows = _excelAccessor.ReadExcel<CustomerSpuImportFormat>(stream, HeaderRowCount);

        var messageBuilder = new StringBuilder();

        for (int index = 0; index < rows.Count; index++)
        {
            CustomerSpuImportFormat row = rows[index];
            int rowNumber = FirstDataRowNumber + index;

            try
            {
                await _commandBus.SendAsync(
                    new ImportCustomerSpuCommand(
                        productType,
                        row.Code ?? string.Empty,
                        row.Name ?? string.Empty,
                        row.BagNumber,
                        row.CompanyCode ?? string.Empty,
                        row.SalesSpuCode ?? string.Empty,
                        row.BrandCode ?? string.Empty
                    ),
                    cancellationToken
                );

                _ = messageBuilder.Append($"第{rowNumber}行:导入成功!").Append('\n');
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                _ = messageBuilder.Append($"第{rowNumber}行:{exception.Message}").Append('\n');
            }
        }

        string message = messageBuilder.ToString().TrimEnd('\n');

        // 与 Java 一致: 有任何一行结果就把整份明细抛成 APP_SHOW_TIP, 前端直接展示
        if (message.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, message);
        }
    }
}
