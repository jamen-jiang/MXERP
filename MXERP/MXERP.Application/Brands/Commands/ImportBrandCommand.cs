using MXERP.Domain.Brands;
using Snow.Messaging;

namespace MXERP.Application.Brands.Commands;

/// <summary>
/// 导入品牌命令: 不存在则新建, 存在则修改(对应 Java 的 ImportBrandCommand)
/// </summary>
public sealed class ImportBrandCommand : ICommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">品牌代码</param>
    /// <param name="name">品牌名称</param>
    /// <param name="remark">备注</param>
    public ImportBrandCommand(string code, string name, string? remark)
    {
        Code = code;
        Name = name;
        Remark = remark;
    }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string Code { get; private set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; private set; }
}

/// <summary>
/// 导入品牌处理器: 走领域服务的 importGenerate 语义
/// </summary>
public sealed class ImportBrandCommandHandler : ICommandHandler<ImportBrandCommand>
{
    private readonly IBrandDomainService _domainService;
    private readonly IBrandRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="domainService">品牌领域服务</param>
    /// <param name="repository">品牌仓储</param>
    public ImportBrandCommandHandler(IBrandDomainService domainService, IBrandRepository repository)
    {
        _domainService = domainService;
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(ImportBrandCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        Brand brand = await _domainService.ImportGenerateAsync(
            command.Code,
            command.Name,
            command.Remark,
            cancellationToken
        );

        if (brand.Id == 0)
        {
            await _repository.InsertAsync(brand, autoSave: true, cancellationToken: cancellationToken);
        }
        else
        {
            await _repository.UpdateAsync(brand, autoSave: true, cancellationToken: cancellationToken);
        }

    }
}
