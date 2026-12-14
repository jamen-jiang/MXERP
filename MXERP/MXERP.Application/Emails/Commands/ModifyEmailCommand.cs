using MXERP.Domain.Emails;
using MXERP.Application.Abstractions.Locking;
using MXERP.Common.Consts;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Emails.Commands;

/// <summary>
/// 修改邮件命令(对应 Java 的 ModifyEmailCommand)
/// </summary>
public sealed class ModifyEmailCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">邮件Id</param>
    /// <param name="from">发送人邮箱</param>
    /// <param name="name">发送人名称</param>
    /// <param name="to">收件人</param>
    /// <param name="cc">抄送人(可空)</param>
    /// <param name="subject">标题</param>
    /// <param name="content">内容</param>
    public ModifyEmailCommand(long id, string from, string name, string to, string? cc, string subject, string content)
    {
        Id = id;
        From = from;
        Name = name;
        To = to;
        Cc = cc;
        Subject = subject;
        Content = content;
    }

    /// <summary>
    /// 邮件Id
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 发送人邮箱
    /// </summary>
    public string From { get; }

    /// <summary>
    /// 发送人名称
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// 收件人
    /// </summary>
    public string To { get; }

    /// <summary>
    /// 抄送人(可空)
    /// </summary>
    public string? Cc { get; }

    /// <summary>
    /// 标题
    /// </summary>
    public string Subject { get; }

    /// <summary>
    /// 内容
    /// </summary>
    public string Content { get; }
}

/// <summary>
/// 修改邮件处理器
/// </summary>
[TransientService]
public sealed class ModifyEmailCommandHandler : ICommandHandler<ModifyEmailCommand>
{
    private readonly IEmailRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">邮件仓储</param>
    public ModifyEmailCommandHandler(IEmailRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Email, "command.Id")]
    public async Task HandleAsync(ModifyEmailCommand command, CancellationToken cancellationToken)
    {
        Email model = await _repository.FindAsync(command.Id, cancellationToken)
            ?? throw new UserFriendlyException("邮件不存在!");

        model.Modify(command.From, command.Name, command.To, command.Cc, command.Subject, command.Content);

        await _repository.UpdateAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
