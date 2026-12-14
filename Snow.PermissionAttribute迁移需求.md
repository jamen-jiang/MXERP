# Snow：新增通用 PermissionAttribute 并复用现有权限体系

## 任务目标

在 `Snow.AspNetCore` 中提供通用的 `[Permission]` 特性，让业务项目可以直接写：

```csharp
[Permission("System_User_View")]
[Permission("System_User_Add", "System_User_Modify")]
[Permission("System_User_Add", "System_User_Modify", IsAlso = true)]
```

特性内部必须复用 Snow 已有的 `IPermissionChecker`，不要再复制一套 Claims 解析逻辑。

本任务只修改 Snow，不修改 MXERP。

## 背景

Snow 的认证已经改成 43 字符不透明令牌：

- `ITokenService.LoginAsync` 接收 `IEnumerable<TokenClaim>`。
- 自定义声明保存在服务端 `TokenSession.Claims`。
- `ValidateAsync` 会从会话恢复 `ClaimsPrincipal`，包括 `permission` 声明。

Snow 当前已经有以下权限基础设施：

- `src/Snow.AspNetCore/Security/ClaimPermissionChecker.cs`
- `src/Snow.AspNetCore/Security/PermissionRequirement.cs`
- `src/Snow.AspNetCore/Security/PermissionAuthorizationHandler.cs`
- `src/Snow.AspNetCore/Security/PermissionPolicyProvider.cs`
- `src/Snow.Authorization/Permissions/IPermissionChecker.cs`
- `src/Snow.Authorization/SnowAuthorizationException.cs`

`SnowAspNetCoreModule` 已默认注册：

```csharp
context.Services.TryAddSingleton<IPermissionChecker, ClaimPermissionChecker>();
```

目前缺少的是与 MXERP 现有用法兼容的 `[Permission(params string[])]` 便捷特性。

## 实现要求

### 1. 新增 PermissionAttribute

新增文件：

```text
src/Snow.AspNetCore/Security/PermissionAttribute.cs
```

命名空间：

```csharp
Snow.AspNetCore.Security
```

公开形态：

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PermissionAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
{
    public PermissionAttribute(params string[] permissions);

    public string[] Permissions { get; set; }

    public bool IsAlso { get; set; }

    public Task OnAuthorizationAsync(AuthorizationFilterContext context);
}
```

放在 `Snow.AspNetCore`，不要放在没有 MVC 依赖的 `Snow.Authorization`。

### 2. 保持以下鉴权语义

按此顺序处理：

1. 如果当前 Endpoint 有 `IAllowAnonymous` 元数据，直接放行。
2. `Permissions` 为 `null` 或空数组时，抛出无权限异常。
3. 当前身份未认证时直接返回，让 `AuthorizeAttribute` 的正常认证流程产生 401；不要在这里转成 403。
4. 通过 `HttpContext.RequestServices.GetRequiredService<IPermissionChecker>()` 获取检查器。
5. 对每个权限名执行 `Trim()` 后调用 `IsGrantedAsync`，并传入 `HttpContext.RequestAborted`。
6. `IsAlso = true`：所有权限都通过才放行，任一失败立即拒绝。
7. `IsAlso = false`（默认值）：任一权限通过即放行，全部失败才拒绝。
8. 最终拒绝统一抛出：

```csharp
new SnowAuthorizationException("没有访问权限")
```

不要直接读取 `HttpContext.User.FindAll("permission")`，这部分由 `ClaimPermissionChecker` 负责。

### 3. 补齐 ClaimPermissionChecker 的通配权限兼容

保留现有行为：

- 声明类型为 `permission`。
- 未认证返回 `false`。
- 权限名精确匹配，大小写敏感。
- `*` 表示拥有全部权限。

额外兼容：

```text
*:*:*
```

即用户 Claims 中包含 `*` 或 `*:*:*` 时，任意权限检查都通过。

不要把通配判断重新复制到 `PermissionAttribute` 中。

### 4. 保持现有服务注册方式

- 继续使用 `SnowAspNetCoreModule` 中现有的 `TryAddSingleton<IPermissionChecker, ClaimPermissionChecker>()`。
- 允许业务项目按现有方式替换 `IPermissionChecker`，例如改为数据库实时权限检查。
- 不要在特性内部直接实例化 `ClaimPermissionChecker`。
- 不要增加新的包依赖。

## 明确不做

- 不修改 `TokenService`、`TokenSession`、`TokenClaim` 或不透明令牌认证流程。
- 不重写 `PermissionPolicyProvider`、`PermissionAuthorizationHandler`。
- 不改变 `[Authorize(Policy = "权限名")]` 的现有能力。
- 不把 MXERP 的 `UserPermissionLoader`、角色、岗位、部门等业务逻辑移入 Snow。
- 不改变统一异常响应或 API 返回信封。
- 不要求业务控制器修改 `[Permission]` 的参数写法。

## 测试要求

在 `tests/Snow.Tests` 增加或扩展测试，至少覆盖：

### PermissionAttribute

1. 匿名 Endpoint 直接放行，不调用权限检查器。
2. 已认证但 `Permissions` 为空时抛出 `SnowAuthorizationException`。
3. 未认证时直接返回，不调用权限检查器。
4. 默认 OR：任一权限通过即放行。
5. 默认 OR：全部不通过时拒绝。
6. `IsAlso = true`：全部通过才放行。
7. `IsAlso = true`：任一权限失败即拒绝。
8. 权限名会 `Trim()`，取消令牌会传给 `IPermissionChecker`。

### ClaimPermissionChecker

1. 精确 `permission` 声明通过。
2. 不同权限名不通过。
3. 权限名大小写不同不通过。
4. `*` 通过。
5. `*:*:*` 通过。
6. 没有权限声明不通过。
7. 未认证用户不通过。

如现有测试结构适合，再补一条集成验证：登录时传入 `TokenClaim("permission", "System_User_View")`，经不透明令牌会话恢复身份后，默认权限检查器可以通过该权限。

## 验证与打包

在 Snow 仓库根目录执行并确保成功：

```bash
dotnet build Snow.slnx
dotnet test tests/Snow.Tests/Snow.Tests.csproj
dotnet pack src/Snow.AspNetCore/Snow.AspNetCore.csproj -c Release -o nupkgs
```

如仓库已有格式化或 Analyzer 检查命令，也一并执行。

## 交付说明

完成后请报告：

- 修改和新增的文件。
- 最终鉴权语义是否与上述顺序一致。
- 测试数量及结果。
- 构建结果。
- 生成的 `Snow.AspNetCore` NuGet 包完整路径和版本。

## MXERP 后续接入说明（不属于本次 Snow 修改）

Snow 完成并重新打包后，MXERP 将单独执行：

1. 删除 `MXERP.Web/Filters/PermissionAttribute.cs`。
2. 改用 `Snow.AspNetCore.Security.PermissionAttribute`。
3. 保持所有控制器中的 `[Permission]` 写法不变。
4. 保留登录时通过 `TokenClaim("permission", license)` 写入权限声明的逻辑。
5. 如果 Snow 包版本仍为 `0.1.0`，只清理对应的 `Snow.AspNetCore/0.1.0` NuGet 旧缓存后重新还原，避免继续使用旧 DLL。
