using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SerialNumbers.Commands;

/// <summary>
/// 添加流水号命令: 返回新流水号Id(对应 Java 的 AddSerialNumberCommand)
/// <para>Java 在命令构造器里做 <c>StringUtils.trimToEmpty(type/prefix)</c>、<c>trimToNull(dateFormat)</c>
/// 与 <c>Objects.requireNonNullElse(isSplit, false)</c>, 这里照搬同样的归一化, 让领域层只处理干净入参。</para>
/// </summary>
/// <remarks>
/// 不 sealed: 修改命令在它基础上多一个 Id, 对应 Java 的 ModifySerialNumberCommand extends AddSerialNumberCommand。
/// </remarks>
public class AddSerialNumberCommand : ICommand<long>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">类型</param>
    /// <param name="prefix">前缀</param>
    /// <param name="dateFormat">时间格式(可空)</param>
    /// <param name="pad">补充数量</param>
    /// <param name="padSymbol">补充符号</param>
    /// <param name="isSplit">是否分割(可空, 默认 false)</param>
    /// <param name="splitSymbol">分割符号</param>
    /// <param name="rule">规则(可空)</param>
    public AddSerialNumberCommand(
        string type,
        string prefix,
        string? dateFormat,
        int pad,
        string padSymbol,
        bool? isSplit,
        string splitSymbol,
        string? rule)
    {
        Type = type.Trim();
        Prefix = prefix.Trim();
        DateFormat = dateFormat.IsNullOrWhiteSpace() ? null : dateFormat.Trim();
        Pad = pad;
        PadSymbol = padSymbol;
        IsSplit = isSplit ?? false;
        SplitSymbol = splitSymbol;
        Rule = rule;
    }

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 前缀
    /// </summary>
    public string Prefix { get; private set; }

    /// <summary>
    /// 时间格式(可空)
    /// </summary>
    public string? DateFormat { get; private set; }

    /// <summary>
    /// 补充数量
    /// </summary>
    public int Pad { get; private set; }

    /// <summary>
    /// 补充符号
    /// </summary>
    public string PadSymbol { get; private set; }

    /// <summary>
    /// 是否分割
    /// </summary>
    public bool IsSplit { get; private set; }

    /// <summary>
    /// 分割符号
    /// </summary>
    public string SplitSymbol { get; private set; }

    /// <summary>
    /// 规则(可空)
    /// </summary>
    public string? Rule { get; private set; }
}

/// <summary>
/// 添加流水号处理器
/// </summary>
[TransientService]
public sealed class AddSerialNumberCommandHandler : ICommandHandler<AddSerialNumberCommand, long>
{
    private readonly ISerialNumberFactory _factory;
    private readonly ISerialNumberRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="factory">流水号工厂: 负责类型/前缀唯一性校验</param>
    /// <param name="repository">流水号仓储</param>
    public AddSerialNumberCommandHandler(ISerialNumberFactory factory, ISerialNumberRepository repository)
    {
        _factory = factory;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<long> HandleAsync(AddSerialNumberCommand command, CancellationToken cancellationToken)
    {
        SerialNumber model = await _factory.CreateAsync(
            command.Type,
            command.Prefix,
            command.DateFormat,
            command.Pad,
            command.PadSymbol,
            command.IsSplit,
            command.SplitSymbol,
            command.Rule,
            cancellationToken);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);

        return model.Id;
    }
}

