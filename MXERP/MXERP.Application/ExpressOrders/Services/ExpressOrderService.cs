using System.Globalization;
using MXERP.Application.ExpressOrders.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.ExpressOrders;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Services;

/// <summary>
/// 快递单服务: 导入快递单 / 导入快递单项
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExpressOrderService(246L)。两边都是**单行表头**的原始行读取(ReadRawExcel 默认 1)。
/// 与 Java 的差异: Java 的 importItem 在有行级错误时抛不带状态码的 ApiException;
/// C# 统一抛 ApiException(ApiStatus.AppShowTip, message) 以复用同一套响应包装。
/// </remarks>
[ScopedService]
public sealed class ExpressOrderService
{
    private const int HeaderRowCount = 1;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;
    private readonly IExpressOrderRepository _expressOrderRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    /// <param name="expressOrderRepository">快递单仓储</param>
    public ExpressOrderService(ICommandBus commandBus, IExcelAccessor excelAccessor, IExpressOrderRepository expressOrderRepository)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
        _expressOrderRepository = expressOrderRepository;
    }

    /// <summary>
    /// 导入快递单
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<Dictionary<string, object?>> rows = _excelAccessor.ReadRawExcel(stream, HeaderRowCount);

        System.Text.StringBuilder message = new();
        int rowNumber = 1;
        foreach (Dictionary<string, object?> row in rows)
        {
            rowNumber++;

            string number = ReadText(row, "运单号");
            string customerCode = ReadText(row, "客户订单号");

            List<string> errors = [];
            if (string.IsNullOrWhiteSpace(number))
            {
                errors.Add("运单号不能为空");
            }

            if (string.IsNullOrWhiteSpace(customerCode))
            {
                errors.Add("客户订单号不能为空");
            }

            if (errors.Count > 0)
            {
                message.Append($"第{rowNumber}行:{string.Join(',', errors)}\n");
                continue;
            }

            ExpressOrder? existing = await _expressOrderRepository.GetByNumberAsync(number, cancellationToken);
            try
            {
                if (existing is null)
                {
                    await _commandBus.SendAsync(new AddExpressOrderCommand(number, customerCode), cancellationToken);
                }
                else
                {
                    await _commandBus.SendAsync(new ModifyExpressOrderCommand(existing.Id, number, customerCode), cancellationToken);
                }

                message.Append($"第{rowNumber}行:导入成功!\n");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append($"第{rowNumber}行:{exception.Message}\n");
            }
        }

        string result = message.ToString().TrimEnd('\n');
        if (result.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, result);
        }
    }

    /// <summary>
    /// 导入快递单项
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportItemAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        List<Dictionary<string, object?>> rows = _excelAccessor.ReadRawExcel(stream, HeaderRowCount);

        System.Text.StringBuilder message = new();
        List<ExpressOrderItemPayload> items = [];
        int rowNumber = 1;
        foreach (Dictionary<string, object?> row in rows)
        {
            rowNumber++;

            string grid = ReadText(row, "格口编号");
            string orderNumber = ReadText(row, "订单编号");
            string lensName = ReadText(row, "商品名称");
            string customerCode = ReadText(row, "客户编号");
            string qtyText = ReadText(row, "商品数量");
            string expressOrderNumber = ReadText(row, "顺丰单号");
            string customerPONumber = ReadText(row, "客人订单号");

            List<string> errors = [];
            if (string.IsNullOrWhiteSpace(grid))
            {
                errors.Add("格口编号不能为空");
            }

            if (string.IsNullOrWhiteSpace(orderNumber))
            {
                errors.Add("订单编号不能为空");
            }

            if (string.IsNullOrWhiteSpace(lensName))
            {
                errors.Add("商品名称不能为空");
            }

            if (string.IsNullOrWhiteSpace(customerCode))
            {
                errors.Add("客户编号不能为空");
            }

            if (string.IsNullOrWhiteSpace(qtyText))
            {
                errors.Add("商品数量不能为空");
            }

            if (string.IsNullOrWhiteSpace(expressOrderNumber))
            {
                errors.Add("顺丰单号不能为空");
            }

            if (string.IsNullOrWhiteSpace(customerPONumber))
            {
                errors.Add("客人订单号不能为空");
            }

            if (errors.Count > 0)
            {
                message.Append($"第{rowNumber}行:{string.Join(',', errors)}\n");
                continue;
            }

            items.Add(new ExpressOrderItemPayload
            {
                RowNumber = rowNumber,
                ExpressOrderNumber = expressOrderNumber,
                Grid = grid,
                OrderNumber = orderNumber,
                CustomerPONumber = customerPONumber,
                LensName = lensName,
                Qty = ParseQty(qtyText),
            });
        }

        // 行级错误直接抛, 不进入统一导入
        string rowErrors = message.ToString().TrimEnd('\n');
        if (rowErrors.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, rowErrors);
        }

        if (items.Count > 0)
        {
            try
            {
                await _commandBus.SendAsync(new ImportExpressOrderItemCommand(items), cancellationToken);
                message.Append("导入成功!\n");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                string rowsText = string.Join(',', items.Select(x => x.RowNumber).OrderBy(x => x));
                message.Append($"第{rowsText}行:{exception.Message}\n");
            }
        }

        string result = message.ToString().TrimEnd('\n');
        if (result.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, result);
        }
    }

    private static string ReadText(Dictionary<string, object?> row, string column)
    {
        if (!row.TryGetValue(column, out object? value) || value is null)
        {
            return string.Empty;
        }

        return value.ToString() ?? string.Empty;
    }

    private static int ParseQty(string? qtyText)
    {
        if (string.IsNullOrWhiteSpace(qtyText))
        {
            return 0;
        }

        return int.TryParse(qtyText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty) ? qty : 0;
    }
}
