# Nanafey 开发约定

## 1. 工作区与架构

- `Ellen` 是 .NET 10 服务端项目，服务端代码保持 `Ellen` 命名空间。HTTP 层负责 SDK、Dispatch、热更静态文件和 GM。游戏请求经 UDP/KCP 网关进入业务处理器。
- `Ellen/Game` 用 `Player` 组合各玩法 Logic。`Ellen/Database` 用 EF Core SQLite 管理账号、票据和玩家存档。日志由 Serilog 写入控制台与 `Ellen/logs`。
- 网络协议依赖同级的 `../AbcConfig/AbcDumper.Proto`、`../AbcConfig/AbcDumper.Bin.Serialization` 和 `../AbcConfig/AbcDumper.Proto.Build`。`CmdId` 和 `CmdId.Build` 属于本仓库。

## 2. 协议解混淆与代码生成

| 映射内容 | 维护位置 | 生成方式 |
| --- | --- | --- |
| 命令号对应的消息名称 | `CmdId/NameTranslation.txt` | `CmdId.Build` 结合 `CmdId/CmdIds.txt` 生成 `Nanafey.Protocol.CmdId` |
| Proto 消息、字段与枚举名称 | `../AbcConfig/AbcDumper.Proto/NameTranslation.txt` | `AbcDumper.Proto.Build` 结合共享 schema 生成 C# 网络协议模型 |

- 开发中确认混淆名称的语义后，把映射写入对应的 `NameTranslation.txt`。同一消息在 CmdId 和 Proto 中均有映射时，同步两处命名。
- 两份 `NameTranslation.txt` 统一使用 `;` 注释。映射需对照目标版本的客户端、Dump 或协议记录。暂未确认语义的条目保留原始名称。
- 语义重命名只改映射表。保留 `../AbcConfig/AbcDumper.Proto/dump.proto`、生成文件及协议编号、字段 tag、类型和封包布局。修改映射后从仓库根目录构建 `Nanafey.slnx`。
- 游戏网络消息使用 `AbcProtoSerializer`，统一由 `AbcProtoSerializer.Default` 反序列化正文。客户端与参考服版本不同时，参考服只用于对照业务流程，协议以当前客户端为准。

## 3. 网关与 HTTP

- 请求统一在 `Ellen/Gateway/GatewayRouter.cs` 注册。按功能放入 `XxxHandlers`，入口使用 `OnXxxReq(GatewaySession session, byte[] body)`。处理器负责解析正文、调用 Logic 和发送应答。
- 空应答集中在 `GatewayRouter.cs` 的映射中，仅登记已核对的请求与应答配对。未知消息保留原名。正常业务使用强类型协议构造应答。
- 会话校验由路由和登录流程负责。重复登录、踢线及断线清理须核对当前会话实例。Socket 或 KCP 底层调整须有当前版本的协议依据。
- Dispatch 区服列表、网关详情及六类热更地址统一维护在 `Ellen/Http/DispatchEndpoints.cs`。当前快照为 `CNCBWindows0.75.2`，热更地址使用服务器对外地址的 `/autopatch`，从 `Ellen/Autopatch` 提供文件。更新快照时核对客户端版本、目录及清单。
- SDK 账号与票据走本地身份系统。更改登录配置时分别核对账号解密、密码校验和令牌校验。日志使用包号、正文长度、会话号等诊断信息，避免记录密码、完整票据、私钥或会话密钥。

## 4. 玩家状态与存档

- `Player` 持有 `SyncRoot`、当前会话、`PlayerSaveData`、脏标记及各 Logic。具体业务放进对应的 `PlayerLogicBase` 组件，构造函数接收 `Player`。
- 组件各自维护存档切片，跨模块通过公开业务方法和 `Player.Trigger` 协作。创建、加载、登录和存盘前的处理沿用 `OnCreate`、`OnLoad`、`OnLogin`、`BeforeSave`。
- 在 `SyncRoot` 下读取和修改玩家状态，状态变更后标脏，通过 `Player.Save()` 落盘。持久化失败应按失败处理。重复请求涉及的进度和结算应可安全重试。
- 玩家存档 schema 维护在 `Ellen/Database/PlayerSaveData.proto`，字段从 1 编号，由 `protobuf-net.BuildTools` 在服务端项目内生成 `Ellen.Database` 类型。沿用单个存档 BLOB 和现有数据库表。按当前开发阶段要求维护存档结构。
- 沿用现有组件与 Handler 的直接调用。玩法开发覆盖实际状态变更、存档与重登恢复，按需要补应答和通知。

## 5. 验证与交付

- 实现变更后从根目录运行 `dotnet build Nanafey.slnx`，检查编译结果。仅文档变更核对路径和命令即可。验证范围按用户要求执行。
- 联调使用独立端口和临时 SQLite 文件。区分服务端构建、请求回归和实机验收。入场验收需在同一会话确认场景请求、加载与移动，以当前客户端日志为准。
- 调查记录写入 `docs/NOTE.md`，包含客户端版本、可复核证据和待验证结论。提交前检查改动范围，保留用户已有改动和存档。
