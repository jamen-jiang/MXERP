using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.Attachments.Commands;
using MXERP.Application.Attachments.Queries;
using MXERP.Common.Exceptions;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 附件管理
/// </summary>
[Tags("附件管理")]
public sealed class AttachmentController : ApiControllerBase
{
    private readonly ICommandBus _commandBus;
    private readonly IQueryBus _queryBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryBus">查询总线</param>
    public AttachmentController(ICommandBus commandBus, IQueryBus queryBus)
    {
        _commandBus = commandBus;
        _queryBus = queryBus;
    }

    /// <summary>
    /// 上传图片
    /// </summary>
    /// <param name="file">文件</param>
    /// <param name="ownerType">持有者类型</param>
    /// <param name="ownerId">持有者Id(可空)</param>
    /// <returns>附件</returns>
    [EndpointSummary("上传图片")]
    [HttpPost]
    public async Task<AttachmentDto> UploadImage([FromForm] IFormFile? file, [FromForm] string ownerType, [FromForm] long? ownerId)
    {
        if (file is null || file.Length == 0)
        {
            throw new ApiException("文件接收异常");
        }

        await using Stream stream = file.OpenReadStream();
        // 命令持有流, 处理器写完 FTP 才返回, 因此这里可以用 using 作用域
        return await _commandBus.SendAsync(new AddAttachmentCommand(stream, file.FileName, file.ContentType, ownerType, ownerId));
    }

    /// <summary>
    /// 按Ids获取附件列表
    /// </summary>
    /// <param name="query">查询</param>
    /// <returns>附件列表</returns>
    [EndpointSummary("按Ids获取附件列表")]
    [HttpGet]
    public Task<List<AttachmentDto>> Get([FromQuery] GetAttachmentsByIdsQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return _queryBus.QueryAsync(query);
    }

    /// <summary>
    /// 按持有者获取附件列表
    /// </summary>
    /// <param name="query">查询</param>
    /// <returns>附件列表</returns>
    [EndpointSummary("按持有者获取附件列表")]
    [HttpGet]
    public Task<List<AttachmentDto>> GetAttachments([FromQuery] GetAttachmentsByOwnerQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return _queryBus.QueryAsync(query);
    }
}
