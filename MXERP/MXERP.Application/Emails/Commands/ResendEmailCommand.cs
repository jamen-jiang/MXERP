using MXERP.Domain.Emails;
using Snow.DependencyInjection;
using Snow.Emailing;
using Snow.Messaging;
using DomainEmailAttachment = MXERP.Domain.Emails.EmailAttachment;

namespace MXERP.Application.Emails.Commands;

/// <summary>
/// 重发邮件命令(对应 Java 的 ResendEmailCommand)
/// </summary>
public sealed class ResendEmailCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">邮件Id列表</param>
    public ResendEmailCommand(IReadOnlyList<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 邮件Id列表
    /// </summary>
    public IReadOnlyList<long> Ids { get; }
}

/// <summary>
/// 重发邮件处理器
/// </summary>
/// <remarks>
/// 与 Java 的 ResendEmailCommandHandler 一致: 逐封重发, 单封失败只把异常记到该封邮件上, 不影响其余邮件。
/// </remarks>
[TransientService]
public sealed class ResendEmailCommandHandler : ICommandHandler<ResendEmailCommand>
{
    private readonly IEmailRepository _repository;
    private readonly IEmailSender _emailSender;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">邮件仓储</param>
    /// <param name="emailSender">邮件发送器</param>
    public ResendEmailCommandHandler(IEmailRepository repository, IEmailSender emailSender)
    {
        _repository = repository;
        _emailSender = emailSender;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ResendEmailCommand command, CancellationToken cancellationToken)
    {
        foreach (long id in command.Ids)
        {
            // 附件随聚合一起取: 重发要把原始附件重新挂上
            Email? model = await _repository.GetWithAttachmentsAsync(id, cancellationToken);
            if (model is null)
            {
                continue;
            }

            Exception? exception = null;
            try
            {
                var message = new EmailMessage()
                {
                    Subject = model.Subject,
                    HtmlBody = model.Content,
                    TextBody = model.Content,
                };

                if (!model.From.IsNullOrWhiteSpace())
                {
                    message.From = new EmailAddress(model.From, model.Name);
                }

                foreach (EmailAddress address in ParseAddresses(model.To))
                {
                    message.To.Add(address);
                }

                foreach (EmailAddress address in ParseAddresses(model.Cc))
                {
                    message.Cc.Add(address);
                }

                foreach (DomainEmailAttachment attachment in model.GetEmailAttachments())
                {
                    if (attachment.Data is null)
                    {
                        continue;
                    }

                    // Snow 的附件类与领域类同名, 这里用全限定名区分
                    message.Attachments.Add(new Snow.Emailing.EmailAttachment(attachment.FileName, attachment.Data));
                }

                await _emailSender.SendAsync(message, cancellationToken);
            }
            catch (Exception ex)
            {
                exception = ex;
            }
            finally
            {
                // 与 Java 的 finally 一致: 成功与失败都要把发送结果写回
                model.Modify(exception);
                await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
            }
        }
    }

    /// <summary>
    /// 解析地址文本: 库里存的是分号分隔的多个地址, 也兼容逗号与"名字 &lt;a@b.com&gt;"
    /// </summary>
    /// <param name="value">地址文本(可空)</param>
    /// <returns>地址列表</returns>
    private static List<EmailAddress> ParseAddresses(string? value)
    {
        if (value.IsNullOrWhiteSpace())
        {
            return [];
        }

        List<EmailAddress> addresses = [];
        foreach (string part in value!.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            addresses.Add(EmailAddress.Parse(part));
        }

        return addresses;
    }
}
