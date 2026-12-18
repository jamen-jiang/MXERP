using Microsoft.Extensions.Options;
using MXERP.Application.Abstractions.Integration.HkoTracking;
using MXERP.Application.Config;
using MXERP.Application.EndProductStockActionLogStatistics.Queries;
using MXERP.Application.RetailOrders.Commands;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.CustomerGroups;
using MXERP.Domain.RetailOrders;
using MXERP.Domain.RetailOrderWorkSteps;
using MXERP.Domain.Stores;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Emailing;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Templating;

namespace MXERP.Application.Jobs.Services;

/// <summary>
/// 后台任务集合(对应 Java 侧 JobService)
/// </summary>
/// <remarks>
/// <para>JobExecutor 按 BeanName 从 DI 解析服务，并按 MethodName 动态调用；数据库配置沿用 Java 侧名称。</para>
/// <para>方法名与 Java 保持一致，数据库里已配好的 Job 记录可以直接沿用。</para>
/// </remarks>
[ScopedService]
public sealed class JobService
{
    /// <summary>
    /// 日期格式: yyyyMMdd
    /// </summary>
    private const string DateFormat = "yyyyMMdd";

    /// <summary>
    /// 模板变量里的日期格式
    /// </summary>
    private const string TemplateDateFormat = "yyyy-MM-dd";

    /// <summary>
    /// HKO 同步批量大小
    /// </summary>
    private const int HkoBatchSize = 200;

    /// <summary>
    /// HKO 同步单次取数上限: 散镜订单
    /// </summary>
    private const int HkoOrderLimit = 2000;

    /// <summary>
    /// HKO 同步单次取数上限: 散镜订单跟踪
    /// </summary>
    private const int HkoTrackingLimit = 5000;

    /// <summary>
    /// 客户代码: AS500 用客户分组, 其余用门店
    /// </summary>
    private const string CustomerCodeAs500 = "AS500";

    /// <summary>
    /// 组织/区域/来源区域/工序代号/工序名称/电脑名 统一值
    /// </summary>
    private const string Mx = "MX";

    /// <summary>
    /// 完整流水号前缀
    /// </summary>
    private const string MxmePrefix = "MXME";

    /// <summary>
    /// 邮件附件扩展名
    /// </summary>
    private const string ExcelExtension = ".xlsx";

    private readonly IQueryBus _queryBus;
    private readonly ICommandBus _commandBus;
    private readonly IEmailSender _emailSender;
    private readonly IOptions<EmailOptions> _emailOptions;
    private readonly IOptions<EmailSendOptions> _emailSendOptions;
    private readonly ITemplateRenderer _templateRenderer;
    private readonly IRetailOrderRepository _retailOrderRepository;
    private readonly IRetailOrderWorkStepRepository _workStepRepository;
    private readonly ICustomerGroupRepository _customerGroupRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IHkoTrackingClient _hkoTrackingClient;

    /// <summary>
    /// 构造器
    /// </summary>
    public JobService(
        IQueryBus queryBus,
        ICommandBus commandBus,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions,
        IOptions<EmailSendOptions> emailSendOptions,
        ITemplateRenderer templateRenderer,
        IRetailOrderRepository retailOrderRepository,
        IRetailOrderWorkStepRepository workStepRepository,
        ICustomerGroupRepository customerGroupRepository,
        IStoreRepository storeRepository,
        IHkoTrackingClient hkoTrackingClient
    )
    {
        _queryBus = queryBus;
        _commandBus = commandBus;
        _emailSender = emailSender;
        _emailOptions = emailOptions;
        _emailSendOptions = emailSendOptions;
        _templateRenderer = templateRenderer;
        _retailOrderRepository = retailOrderRepository;
        _workStepRepository = workStepRepository;
        _customerGroupRepository = customerGroupRepository;
        _storeRepository = storeRepository;
        _hkoTrackingClient = hkoTrackingClient;
    }

    /// <summary>
    /// 发送成品出入库记录统计报表邮件(对应 Java sendEndProductStockActionLogStatisticsEmail)
    /// </summary>
    public async Task SendEndProductStockActionLogStatisticsEmailAsync()
    {
        DateTime yesterday = DateTime.Today.AddDays(-1);

        var query = new ExportFixedEndProductStockActionLogStatisticsQuery()
        {
            FinishedTimeStart = yesterday,
            FinishedTimeEnd = yesterday.AddDays(1).AddTicks(-1),
        };

        FileDto result = await _queryBus.QueryAsync<FileDto>(query);

        EmailSendItemOptions config = _emailSendOptions
            .Value
            .EndProductStockActionLogStatisticsEmailConfig;
        string title = config.Title + yesterday.ToString(DateFormat);
        string content = RenderContent(config.Content, yesterday);

        await SendEmailAsync(config, title, content, title + ExcelExtension, result.Buffer);
    }

    /// <summary>
    /// 发送半成品出入库记录统计报表邮件(对应 Java sendSemiProductStockActionLogStatisticsEmail)
    /// </summary>
    public async Task SendSemiProductStockActionLogStatisticsEmailAsync()
    {
        DateTime date = DateTime.Now.AddDays(-1);
        DateTime yesterday = date.Date;

        var query = new ExportSpuStockActionLogStatisticsDetailQuery()
        {
            ProductType = nameof(ProductTypeEnum.SemiProduct),
            // 报表区间: 昨天所在月的 1 号 00:00:00 ~ 昨天当前时刻(月累计到昨天, 对齐 Java 逻辑)
            FinishedTimeStart = new DateTime(
                yesterday.Year,
                yesterday.Month,
                1,
                0,
                0,
                0,
                DateTimeKind.Unspecified
            ),
            FinishedTimeEnd = date,
        };

        FileDto result = await _queryBus.QueryAsync<FileDto>(query);

        EmailSendItemOptions config = _emailSendOptions
            .Value
            .SemiProductStockActionLogStatisticsEmailConfig;
        string title = config.Title + yesterday.ToString(DateFormat);
        string content = RenderContent(config.Content, yesterday);

        await SendEmailAsync(config, title, content, title + ExcelExtension, result.Buffer);
    }

    /// <summary>
    /// 同步散镜订单与流转记录到 HkoTracking(对应 Java syncRetailOrderToHkoTracking)
    /// </summary>
    public async Task SyncRetailOrderToHkoTrackingAsync()
    {
        await SyncOrdersAsync();
        await SyncTrackingsAsync();
    }

    private async Task SyncOrdersAsync()
    {
        List<RetailOrder> orders = await _retailOrderRepository.GetUnsyncedListAsync(HkoOrderLimit);
        if (orders.Count == 0)
        {
            return;
        }

        // 批量查公司、门店, 避免逐条查
        Dictionary<long, CustomerGroup> customerGroupMap = await LoadCustomerGroupsAsync(orders);
        Dictionary<long, Store> storeMap = await LoadStoresAsync(orders);

        List<BomOrderRequest> requests = orders
            .Select(x => ToBomOrderRequest(x, customerGroupMap, storeMap))
            .ToList();

        foreach (List<BomOrderRequest> batch in Paging(requests, HkoBatchSize))
        {
            ApiResult<object> response = await _hkoTrackingClient.BulkAddBomOrderAsync(
                new BomOrderBatchRequest { BomOrders = batch }
            );

            if (!response.IsSuccess)
            {
                throw new UserFriendlyException(response.Message);
            }

            // 命令为单条, 逐条发送标记已同步
            foreach (BomOrderRequest request in batch)
            {
                try
                {
                    await _commandBus.SendAsync(
                        new SyncToHkoTrackingRetailOrderCommand(request.Id)
                    );
                }
                catch (Exception)
                {
                    // 单条标记失败不阻断整批: 下次任务会重新取到未同步的订单
                }
            }
        }
    }

    private async Task SyncTrackingsAsync()
    {
        List<RetailOrderTracking> trackings =
            await _retailOrderRepository.GetUnsyncedTrackingListAsync(HkoTrackingLimit);
        if (trackings.Count == 0)
        {
            return;
        }

        // 批量查订单
        List<long> orderIds = trackings.Select(x => x.RetailOrderId).Distinct().ToList();
        Dictionary<long, RetailOrder> orderMap = (
            await _retailOrderRepository.GetListByIdsAsync(orderIds)
        ).ToDictionary(x => x.Id);

        // 批量查工序
        List<long> workStepIds = trackings
            .Where(x => x.WorkStepId.HasValue)
            .Select(x => x.WorkStepId!.Value)
            .Distinct()
            .ToList();
        Dictionary<long, RetailOrderWorkStep> workStepMap =
            workStepIds.Count == 0
                ? new Dictionary<long, RetailOrderWorkStep>()
                : (await _workStepRepository.GetListByIdsAsync(workStepIds)).ToDictionary(x =>
                    x.Id
                );

        List<BomOrderFlowPathRequest> requests = trackings
            .Select(x => ToBomOrderFlowPathRequest(x, orderMap, workStepMap))
            .ToList();

        foreach (List<BomOrderFlowPathRequest> batch in Paging(requests, HkoBatchSize))
        {
            ApiResult<object> response = await _hkoTrackingClient.BulkAddBomOrderFlowPathAsync(
                new BomOrderFlowPathBatchRequest { BomOrderFlowPaths = batch }
            );

            if (!response.IsSuccess)
            {
                throw new UserFriendlyException(response.Message);
            }

            foreach (BomOrderFlowPathRequest request in batch)
            {
                try
                {
                    await _commandBus.SendAsync(
                        new SyncToHkoTrackingRetailOrderTrackingCommand(
                            request.Id,
                            request.RetailOrderId
                        )
                    );
                }
                catch (Exception)
                {
                    // 同上: 单条失败留待下次重试
                }
            }
        }
    }

    private static BomOrderRequest ToBomOrderRequest(
        RetailOrder order,
        IReadOnlyDictionary<long, CustomerGroup> customerGroupMap,
        IReadOnlyDictionary<long, Store> storeMap
    )
    {
        RetailOrderItem? itemR = FindItemByEyeType(order, EyeTypeEnum.R);
        RetailOrderItem? itemL = FindItemByEyeType(order, EyeTypeEnum.L);
        string number = order.Number;

        var request = new BomOrderRequest()
        {
            Id = order.Id,
            Organization = Mx,
            Zone = Mx,
            SequenceNumber = number,
            FromZone = Mx,
            HkSequenceNumber = order.HkNumber,
            DeliveryDate = order.OutGood.ToString(),
            TimeOut = order.OutGoodTime,
            OrderNumber = order.CustomerOrderNumber,
        };

        // PD: 左右一致取一个, 否则 R/L 拼接
        if (itemR is not null && itemL is not null)
        {
            request.Pd =
                itemR.Pd == itemL.Pd
                    ? FormatDouble(itemR.Pd)
                    : FormatDouble(itemR.Pd) + "/" + FormatDouble(itemL.Pd);
        }

        if (itemR is not null)
        {
            request.LensR = itemR.SalesSpuCode;
            request.Sphr = itemR.Sph;
            request.Cylr = itemR.Cyl;
            request.Axisr = itemR.Axis ?? 0;
            request.Addr = itemR.Add ?? 0;
            request.QtyR = (int)itemR.Qty;
            request.Cpr = FormatDouble(itemR.CenterThickness);
            request.Cutr = itemR.KnifeSide;
            request.BaseR = itemR.Base;
            request.DecenterR = itemR.Decenter;
            request.PrismR = itemR.Prism;
        }

        if (itemL is not null)
        {
            request.LensL = itemL.SalesSpuCode;
            request.Sphl = itemL.Sph;
            request.Cyll = itemL.Cyl;
            request.Axisl = itemL.Axis ?? 0;
            request.Addl = itemL.Add ?? 0;
            request.QtyL = (int)itemL.Qty;
            request.Cpl = FormatDouble(itemL.CenterThickness);
            request.Cutl = itemL.KnifeSide;
            request.BaseL = itemL.Base;
            request.DecenterL = itemL.Decenter;
            request.PrismL = itemL.Prism;
        }

        // 日期
        request.OrderDate = order.CreationTime;
        request.PutDate = order.CreationTime;

        // 工艺: 镜架
        request.FrameMode = order.Process?.Frame;

        // 客户: 客户分组代码为 AS500 时用客户分组, 否则用门店
        customerGroupMap.TryGetValue(order.CustomerGroupId, out CustomerGroup? customerGroup);
        storeMap.TryGetValue(order.StoreId, out Store? store);
        bool isAs500 = customerGroup is not null && customerGroup.Code == CustomerCodeAs500;
        request.CustomerCode = isAs500 ? customerGroup!.Code : store?.Code;
        request.CustomerName = isAs500 ? customerGroup!.Name : store?.Name;

        // 其他
        request.Gorp = order.Material ?? string.Empty;
        request.BarCode = order.DocumentaryBarCode.IsNullOrWhiteSpace()
            ? number
            : order.DocumentaryBarCode;
        request.Remark = order.Remark;
        request.RefOrderNumber = order.CustomerPONumber;

        return request;
    }

    private static BomOrderFlowPathRequest ToBomOrderFlowPathRequest(
        RetailOrderTracking tracking,
        IReadOnlyDictionary<long, RetailOrder> orderMap,
        IReadOnlyDictionary<long, RetailOrderWorkStep> workStepMap
    )
    {
        var request = new BomOrderFlowPathRequest()
        {
            Id = tracking.Id,
            RetailOrderId = tracking.RetailOrderId,
            FullSequenceNumber =
                MxmePrefix
                + DateTime.Now.ToString(DateFormat)
                + "-"
                + tracking.Id.ToString().PadLeft(11, '0'),
            Organization = Mx,
            Zone = Mx,
            ProcessCode = Mx,
            ProcessName = Mx,
        };

        // 工序名称优先, 没有则用原因
        RetailOrderWorkStep? workStep = null;
        if (tracking.WorkStepId.HasValue)
        {
            workStepMap.TryGetValue(tracking.WorkStepId.Value, out workStep);
        }

        request.ProcessContent = workStep?.Name ?? tracking.Reason ?? string.Empty;

        // 从订单 Map 拿流水号和条码
        if (orderMap.TryGetValue(tracking.RetailOrderId, out RetailOrder? order))
        {
            request.SequenceNumber = order.Number;
            request.BarCode = order.DocumentaryBarCode.IsNullOrWhiteSpace()
                ? order.Number
                : order.DocumentaryBarCode;
        }

        request.LastUpdateDate = tracking.CreationTime;
        request.LastUpdateBy = tracking.Creator;
        request.CreationDate = tracking.CreationTime;
        request.CreatedBy = tracking.Creator;
        request.ComputerName = Mx;

        return request;
    }

    private async Task<Dictionary<long, CustomerGroup>> LoadCustomerGroupsAsync(List<RetailOrder> orders)
    {
        List<long> ids = orders.Select(x => x.CustomerGroupId).Distinct().ToList();
        List<CustomerGroup> customerGroups = await _customerGroupRepository.GetListByIdsAsync(ids);
        return customerGroups.ToDictionary(x => x.Id);
    }

    private async Task<Dictionary<long, Store>> LoadStoresAsync(List<RetailOrder> orders)
    {
        List<long> ids = orders.Select(x => x.StoreId).Distinct().ToList();
        List<Store> stores = await _storeRepository.GetListByIdsAsync(ids);
        return stores.ToDictionary(x => x.Id);
    }

    private async Task SendEmailAsync(
        EmailSendItemOptions config,
        string subject,
        string content,
        string attachmentFileName,
        byte[] attachmentData
    )
    {
        string from = _emailOptions.Value.UserName ?? string.Empty;
        string name = _emailOptions.Value.DefaultFromDisplayName ?? string.Empty;

        var message = new EmailMessage()
        {
            From = new EmailAddress(from, name),
            Subject = subject,
            HtmlBody = content,
            TextBody = content,
        };

        foreach (string address in SplitAddresses(config.To))
        {
            message.To.Add(EmailAddress.Parse(address));
        }

        foreach (string address in SplitAddresses(config.Cc))
        {
            message.Cc.Add(EmailAddress.Parse(address));
        }

        message.Attachments.Add(
            new Snow.Emailing.EmailAttachment(attachmentFileName, attachmentData)
        );

        await _emailSender.SendAsync(message);
    }

    private static List<string> SplitAddresses(string? addresses)
    {
        return addresses.IsNullOrWhiteSpace()
            ? []
            : addresses
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();
    }

    private string RenderContent(string template, DateTime date)
    {
        var variables = new Dictionary<string, object?>()
        {
            ["currentDate"] = date.ToString(TemplateDateFormat),
        };

        return _templateRenderer.Render(template, variables);
    }

    private static RetailOrderItem? FindItemByEyeType(RetailOrder order, EyeTypeEnum eyeType)
    {
        string code = eyeType.ToString();
        return order.RetailOrderItems.FirstOrDefault(x => x.EyeType == code);
    }

    private static IEnumerable<List<T>> Paging<T>(List<T> list, int size)
    {
        for (int index = 0; index < list.Count; index += size)
        {
            yield return list.GetRange(index, Math.Min(size, list.Count - index));
        }
    }

    private static string FormatDouble(double? value)
    {
        return value.HasValue ? value.Value.ToString() : string.Empty;
    }
}
