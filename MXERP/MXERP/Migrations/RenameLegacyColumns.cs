using FluentMigrator;

namespace MXERP.Migrations;

/// <summary>
/// 历史列名 -> 当前实体属性名 的批量重命名。
/// 真正的改名逻辑在 Migrations/RenameLegacyColumns.sql(随生成目录输出, 幂等: 目标列已存在则跳过),
/// 这里只负责把它挂进 FluentMigrator, 让启动时的 MigrateUp 能执行到。
/// </summary>
[Migration(202601010001, "历史列名重命名为当前实体属性名")]

public sealed class RenameLegacyColumns : Migration
{
    /// <inheritdoc />
    public override void Up()
    {
        string scriptPath = Path.Combine(AppContext.BaseDirectory, "Migrations", "RenameLegacyColumns.sql");
        Execute.Sql(File.ReadAllText(scriptPath));
    }

    /// <inheritdoc />
    public override void Down()
    {
        // 改名不可逆: 旧列名由历史版本决定, 无法可靠回推, 这里不做回滚。
    }
}