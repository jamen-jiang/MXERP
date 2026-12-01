using System.Text;
using MXERP.Application.EndProductCodeConfigs.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Services;

/// <summary>
/// 成品代码配置导入编排: 与 Java 侧 EndProductCodeConfigService 一致 —— 先按成品代码找产品, 再逐行下发导入命令
/// <para>Java 版的行为是「只要有行结果就抛 FAIL_APP_SHOW_TIP 把整份明细展示出来」, 这里原样保留, 前端据此弹明细。</para>
/// <para>注意 Java 只在「产品不存在」分支 continue 时不递增行号, 其它分支都会 ++, 这里用 for 循环的 index 统一推算行号, 保证每行都递增。</para>
/// </summary>
[ScopedService]
public sealed class EndProductCodeConfigService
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
    private readonly ISpuRepository _spuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    /// <param name="spuRepository">产品仓储: 按产品类型 + 产品代码找 SpuId</param>
    public EndProductCodeConfigService(ICommandBus commandBus, IExcelAccessor excelAccessor, ISpuRepository spuRepository)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
        _spuRepository = spuRepository;
    }

    /// <summary>
    /// 导入 Excel
    /// </summary>
    /// <param name="stream">上传的文件内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>表示导入过程的任务</returns>
    public async Task ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<EndProductCodeConfigImportFormat> rows = _excelAccessor.ReadExcel<EndProductCodeConfigImportFormat>(stream, HeaderRowCount);

        var messageBuilder = new StringBuilder();

        for (int index = 0; index < rows.Count; index++)
        {
            EndProductCodeConfigImportFormat row = rows[index];
            int rowNumber = FirstDataRowNumber + index;

            Spu? spu = await _spuRepository.GetByProductTypeAndCodeAsync(
                nameof(ProductTypeEnum.EndProduct),
                row.Code ?? string.Empty,
                cancellationToken
            );

            if (spu is null)
            {
                _ = messageBuilder.Append($"第{rowNumber}行:产品{row.Code}不存在!").Append('\n');
                continue;
            }

            try
            {
                await _commandBus.SendAsync(
                    new ImportEndProductCodeConfigCommand(
                        row.Category ?? string.Empty,
                        spu.Id,
                        row.DegreesType ?? string.Empty,
                        row.Sort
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
