using Snow.Excel;
using Snow.Templating;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Departments;
using MXERP.Domain.Emails;
using MXERP.Domain.OrderEvents;
using MXERP.Domain.Posts;
using MXERP.Domain.Users;
using Snow.Emailing;
using Microsoft.Extensions.Options;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.Emails.Commands;

/// <summary>
/// 发送邮件命令(对应 Java 的 SendEmailCommand)
/// </summary>
/// <remarks>
/// 目前只有批量订单下单会用到: 批量订单创建后按订单事件配置给相关人员发通知邮件, 附件是订单镜片明细。
/// </remarks>
public sealed class SendEmailCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    public SendEmailCommand(long bulkOrderId)
    {
        BulkOrderId = bulkOrderId;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long BulkOrderId { get; }
}

/// <summary>
/// 发送邮件处理器
/// </summary>
/// <remarks>
/// <para>与 Java 的 SendEmailCommandHandler 一致: 批量订单 + 订单事件(类型=批量订单, 状态=待处理) 取收件人与抄送人,
/// 用订单事件配置的模板渲染正文, 附上订单明细的 Excel, 发送结果(无论成功失败)都落一封邮件记录。</para>
/// <para>收件人 = 订单事件指定收件人 + 订单事件部门下所有岗位的人员邮箱;
/// 抄送人 = 订单事件指定抄送人 + 命中本单公司的订单事件项的收件人与抄送人。</para>
/// </remarks>
public sealed class SendEmailCommandHandler : ICommandHandler<SendEmailCommand>
{
    /// <summary>
    /// 邮件地址分隔符
    /// </summary>
    private const string AddressSeparator = ";";

    private readonly IBulkOrderRepository _bulkOrderRepository;
    private readonly IBulkOrderItemRepository _bulkOrderItemRepository;
    private readonly IOrderEventRepository _orderEventRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IEmailRepository _emailRepository;
    private readonly ISkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;
    private readonly IEmailSender _emailSender;
    private readonly IOptions<EmailOptions> _emailOptions;
    private readonly ITemplateRenderer _emailTemplateRenderer;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderRepository">批量订单仓储</param>
    /// <param name="bulkOrderItemRepository">批量订单项仓储</param>
    /// <param name="orderEventRepository">订单事件仓储</param>
    /// <param name="postRepository">岗位仓储</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="emailRepository">邮件仓储</param>
    /// <param name="skuInfoService">Sku明细服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    /// <param name="emailSender">邮件发送器</param>
    /// <param name="emailOptions">Snow 邮件选项（发件人地址取 UserName）</param>
    /// <param name="emailTemplateRenderer">邮件模板渲染器</param>
    /// <param name="currentUser">当前登录用户</param>
    public SendEmailCommandHandler(
        IBulkOrderRepository bulkOrderRepository,
        IBulkOrderItemRepository bulkOrderItemRepository,
        IOrderEventRepository orderEventRepository,
        IPostRepository postRepository,
        IUserRepository userRepository,
        IDepartmentRepository departmentRepository,
        IEmailRepository emailRepository,
        ISkuInfoService skuInfoService,
        IExcelWriter excelWriter,
        IEmailSender emailSender,
        IOptions<EmailOptions> emailOptions,
        ITemplateRenderer emailTemplateRenderer,
        ICurrentUser currentUser)
    {
        _bulkOrderRepository = bulkOrderRepository;
        _bulkOrderItemRepository = bulkOrderItemRepository;
        _orderEventRepository = orderEventRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
        _departmentRepository = departmentRepository;
        _emailRepository = emailRepository;
        _skuInfoService = skuInfoService;
        _excelWriter = excelWriter;
        _emailSender = emailSender;
        _emailOptions = emailOptions;
        _emailTemplateRenderer = emailTemplateRenderer;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task HandleAsync(SendEmailCommand command, CancellationToken cancellationToken)
    {
        BulkOrder? bulkOrder = await _bulkOrderRepository.FindAsync(command.BulkOrderId, cancellationToken: cancellationToken);
        if (bulkOrder is null)
        {
            return;
        }

        List<BulkOrderItem> bulkOrderItems = await _bulkOrderItemRepository.GetListByBulkOrderIdAsync(bulkOrder.Id, cancellationToken);

        OrderEvent? orderEvent = await _orderEventRepository.GetByOrderTypeAndOrderStatusAsync(
            nameof(BusinessOrderTypeEnum.BulkOrder),
            nameof(BulkOrderStatusEnum.Pending),
            cancellationToken);
        if (orderEvent is null)
        {
            return;
        }

        List<string> tos = await BuildTosAsync(orderEvent, cancellationToken);
        List<string> ccs = BuildCcs(orderEvent, bulkOrder.CompanyId);

        string strTos = string.Join(AddressSeparator, tos);
        if (strTos.IsNullOrWhiteSpace())
        {
            return;
        }

        string strCcs = string.Join(AddressSeparator, ccs);
        string content = await RenderContentAsync(orderEvent.Template, cancellationToken);

        (string FileName, byte[] Data)? attachment = await BuildAttachmentAsync(bulkOrder, bulkOrderItems, cancellationToken);

        string from = _emailOptions.Value.UserName ?? string.Empty;
        string name = _emailOptions.Value.DefaultFromDisplayName ?? string.Empty;

        Exception? exception = null;
        try
        {
            var message = new EmailMessage()
            {
                From = new EmailAddress(from, name),
                Subject = orderEvent.Subject,
                HtmlBody = content,
                TextBody = content,
            };

            foreach (string address in tos)
            {
                message.To.Add(EmailAddress.Parse(address));
            }

            foreach (string address in ccs)
            {
                message.Cc.Add(EmailAddress.Parse(address));
            }

            if (attachment is not null)
            {
                message.Attachments.Add(new Snow.Emailing.EmailAttachment(attachment.Value.FileName, attachment.Value.Data));
            }

            await _emailSender.SendAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            // 与 Java 一致: 发送失败只把异常记到邮件记录里, 不向上抛
            exception = ex;
        }

        var email = new Email(from, name, strTos, strCcs, orderEvent.Subject, content, exception);
        if (attachment is not null)
        {
            email.AddOrModifyAttachment(null, attachment.Value.FileName, attachment.Value.Data, isDeleted: false);
        }

        await _emailRepository.InsertAsync(email, autoSave: true, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// 组装收件人: 订单事件指定收件人 + 订单事件部门下所有岗位的人员邮箱
    /// </summary>
    /// <param name="orderEvent">订单事件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>收件人邮箱列表(去重, 保持顺序)</returns>
    private async Task<List<string>> BuildTosAsync(OrderEvent orderEvent, CancellationToken cancellationToken)
    {
        List<string> tos = [];
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string address in SplitAddresses(orderEvent.To))
        {
            if (seen.Add(address))
            {
                tos.Add(address);
            }
        }

        List<long> departmentIds = orderEvent.OrderEventDepartments
            .Where(x => !x.IsDeleted)
            .Select(x => x.DepartmentId)
            .Distinct()
            .ToList();
        if (departmentIds.Count == 0)
        {
            return tos;
        }

        List<Post> posts = await _postRepository.GetListByDepartmentIdsAsync(departmentIds, cancellationToken);
        List<long> postIds = posts.Select(x => x.Id).Distinct().ToList();
        if (postIds.Count == 0)
        {
            return tos;
        }

        List<User> users = await _userRepository.GetListByPostIdsAsync(postIds, cancellationToken);
        foreach (User user in users)
        {
            if (user.Email.IsNullOrWhiteSpace())
            {
                continue;
            }

            string address = user.Email!.Trim();
            if (seen.Add(address))
            {
                tos.Add(address);
            }
        }

        return tos;
    }

    /// <summary>
    /// 组装抄送人: 订单事件指定抄送人 + 命中本单公司的订单事件项的收件人与抄送人
    /// </summary>
    /// <param name="orderEvent">订单事件</param>
    /// <param name="companyId">公司Id</param>
    /// <returns>抄送人邮箱列表(去重, 保持顺序)</returns>
    private static List<string> BuildCcs(OrderEvent orderEvent, long companyId)
    {
        List<string> ccs = [];
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (string address in SplitAddresses(orderEvent.Cc))
        {
            if (seen.Add(address))
            {
                ccs.Add(address);
            }
        }

        foreach (OrderEventItem item in orderEvent.OrderEventItems)
        {
            if (item.IsDeleted)
            {
                continue;
            }

            bool matched = item.OrderEventItemCompanys.Any(x => !x.IsDeleted && x.CompanyId == companyId);
            if (!matched)
            {
                continue;
            }

            foreach (string address in SplitAddresses(item.To))
            {
                if (seen.Add(address))
                {
                    ccs.Add(address);
                }
            }

            foreach (string address in SplitAddresses(item.Cc))
            {
                if (seen.Add(address))
                {
                    ccs.Add(address);
                }
            }
        }

        return ccs;
    }

    /// <summary>
    /// 渲染邮件正文
    /// </summary>
    /// <param name="template">模板</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>渲染后的正文</returns>
    private async Task<string> RenderContentAsync(string? template, CancellationToken cancellationToken)
    {
        long userId = _currentUser.Id ?? 0;
        User? user = userId == 0 ? null : await _userRepository.GetWithDetailsAsync(userId, cancellationToken);

        string userName = user?.Name ?? _currentUser.Name ?? string.Empty;
        string organizationName = await GetOrganizationNameAsync(user, cancellationToken);

        var variables = new Dictionary<string, object?>()
        {
            ["organizationName"] = organizationName,
            ["userName"] = userName,
            ["details"] = Array.Empty<object>(),
        };

        return _emailTemplateRenderer.Render(template, variables);
    }

    /// <summary>
    /// 取当前用户所属的第一个部门名称(对应 Java 的 currentUser 首个部门名称)
    /// </summary>
    /// <param name="user">当前用户(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>部门名称, 取不到返回空串</returns>
    private async Task<string> GetOrganizationNameAsync(User? user, CancellationToken cancellationToken)
    {
        if (user is null || user.UserPosts.Count == 0)
        {
            return string.Empty;
        }

        List<long> postIds = user.UserPosts.Where(x => !x.IsDeleted).Select(x => x.PostId).Distinct().ToList();
        if (postIds.Count == 0)
        {
            return string.Empty;
        }

        List<Post> posts = await _postRepository.GetListByIdsAsync(postIds, cancellationToken);
        List<long> departmentIds = posts.Select(x => x.DepartmentId).Distinct().ToList();
        if (departmentIds.Count == 0)
        {
            return string.Empty;
        }

        List<Department> departments = await _departmentRepository.GetListByIdsAsync(departmentIds, cancellationToken);

        return departments.FirstOrDefault()?.Name ?? string.Empty;
    }

    /// <summary>
    /// 生成邮件附件: 批量订单镜片明细
    /// </summary>
    /// <param name="bulkOrder">批量订单</param>
    /// <param name="bulkOrderItems">批量订单项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>附件名与内容, 无明细时返回 null</returns>
    private async Task<(string FileName, byte[] Data)?> BuildAttachmentAsync(BulkOrder bulkOrder, IReadOnlyList<BulkOrderItem> bulkOrderItems, CancellationToken cancellationToken)
    {
        try
        {
            bool isEndProduct = bulkOrder.ProductType == nameof(ProductTypeEnum.EndProduct);

            var workbook = new ExcelWorkbook();
            bool hasSheet = false;

            foreach (BulkOrderItem item in bulkOrderItems)
            {
                List<SkuInfoDto> skuInfos = item.BulkOrderItemSalesSkus
                    .Where(x => !x.IsDeleted)
                    .Select(x => new SkuInfoDto
                    {
                        SalesSkuId = x.SalesSkuId,
                        SalesSpuId = x.SalesSpuId,
                        Qty = x.Qty,
                        SpecAttributes = SpecAttributesDto.From(x.SpecAttributes),
                        OtherAttributes = x.OtherAttributes,
                    })
                    .ToList();
                if (skuInfos.Count == 0)
                {
                    continue;
                }

                List<ExcelSheet> sheets;
                if (isEndProduct)
                {
                    sheets = await _skuInfoService.WriteEndProductSheetsAsync(skuInfos, null, false, QtyTypeEnum.Qty, cancellationToken);
                    foreach (ExcelSheet sheet in sheets)
                    {
                        workbook.AddSheet(sheet);
                        sheet.InsertRow(1);
                    }
                }
                else
                {
                    ExcelSheet? sheet = await _skuInfoService.WriteSemiProductSheetAsync(skuInfos, null, false, QtyTypeEnum.Qty, cancellationToken);
                    if (sheet is null)
                    {
                        continue;
                    }

                    workbook.AddSheet(sheet);
                    sheet.InsertRow(1);
                    sheets = [sheet];
                }

                foreach (ExcelSheet sheet in sheets)
                {
                    WriteSheetHeader(sheet, bulkOrder);
                    sheet.AutoBorder = true;
                    hasSheet = true;
                }
            }

            if (!hasSheet)
            {
                return null;
            }

            WriteSummarySheet(workbook, bulkOrderItems);

            byte[] data = _excelWriter.Write(workbook);
            string fileName = bulkOrder.Number + "-" + bulkOrder.CustomerOrderNumber + ".xlsx";

            return (fileName, data);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"生成批量订单邮件附件失败：{exception.Message}");
        }
    }

    /// <summary>
    /// 在明细工作表首行写订单抬头
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <param name="bulkOrder">批量订单</param>
    private static void WriteSheetHeader(ExcelSheet sheet, BulkOrder bulkOrder)
    {
        ExcelRow row = sheet.Row(1);
        row.Cell(1).Value = "批量订单号:";
        row.Cell(2).Value = bulkOrder.Number;
        row.Cell(4).Value = "客户单号:";
        row.Cell(5).Value = bulkOrder.CustomerOrderNumber;
        row.Cell(7).Value = "客户PO号:";
        row.Cell(8).Value = bulkOrder.CustomerPONumber ?? string.Empty;
        row.Cell(10).Value = "公司订单编号:";
        row.Cell(11).Value = bulkOrder.OrderRef ?? string.Empty;
        row.Cell(13).Value = "客户流水号:";
        row.Cell(14).Value = bulkOrder.CustomerSerialNumber ?? string.Empty;
        row.Cell(16).Value = "运输方式:";
        row.Cell(17).Value = bulkOrder.TransportWay ?? string.Empty;
        row.Cell(19).Value = "备注:";
        row.Cell(20).Value = bulkOrder.Remark ?? string.Empty;
    }

    /// <summary>
    /// 写汇总工作表: 销售产品与数量
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="bulkOrderItems">批量订单项列表</param>
    private static void WriteSummarySheet(ExcelWorkbook workbook, IReadOnlyList<BulkOrderItem> bulkOrderItems)
    {
        ExcelSheet sheet = workbook.AddSheet("Summary");

        sheet.Cell(1, 1).Value = "Lens Code";
        sheet.Cell(1, 2).Value = "Qty";
        sheet.Cell(1, 1).Style.FontBold = true;
        sheet.Cell(1, 2).Style.FontBold = true;

        int rowIndex = 2;
        foreach (BulkOrderItem item in bulkOrderItems)
        {
            sheet.Cell(rowIndex, 1).Value = item.SalesSpuCode;
            sheet.Cell(rowIndex, 2).Value = item.Qty;
            rowIndex++;
        }

        sheet.AutoBorder = true;
    }

    /// <summary>
    /// 拆分地址文本(分号分隔)
    /// </summary>
    /// <param name="value">地址文本(可空)</param>
    /// <returns>地址列表</returns>
    private static List<string> SplitAddresses(string? value)
    {
        if (value.IsNullOrWhiteSpace())
        {
            return [];
        }

        return value!
            .Split(AddressSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => x.Length > 0)
            .ToList();
    }
}
