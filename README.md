# Nanafey

NexusAnima 服务端框架。UDP Socket、KCP 会话和监听逻辑沿用原项目；Dispatch 提供区服列表、区服详情和热更地址；Gateway 处理登录和基础冒险数据。

- 协议项目直接引用同级 `AbcConfig` 仓库。客户端目录在 `Ellen/appsettings.json` 的 `GameData` 下配置。
- 构建时，`CmdId.Build` 从 `CmdId/CmdIds.txt` 和 `CmdId/NameTranslation.txt` 生成 `Nanafey.Protocol.CmdId : ushort`，用于网关注册和日志；NT 使用 `;` 注释，更新后重新构建即可，服务运行时无需命令表。
- SDK 使用 `abc_cn`、`abc_global` 和 `abc` 路由，账号密码及令牌由本地身份系统处理。SDK、Dispatch RSA 均使用 .NET 原生 `RSA.FromXmlString`，直接读取 `Ellen/Keys` 中的 XML 私钥。
- SQLite 默认使用 `Ellen/save/Nanafey-v2.db`。`users` 保存账号，`players` 保存玩家身份和 `Ellen/Database/PlayerSaveData.proto` 定义的存档 BLOB。
- 密码以明文存入 `users.Password`，不使用哈希或盐；`Account:VerifyPassword` 控制密码校验，会话及游戏票据仍由本地数据库校验。开发阶段直接使用新表结构，不提供旧库兼容。

## 密钥

`Ellen/Keys` 只存含完整私钥参数的 `RSAKeyValue` XML。服务端通过 .NET `RSA.FromXmlString` 直接加载，Dispatch 内容加密所需的客户端公钥由对应私钥派生。Patch 继续使用 `ABCPatch/assets` 下的 XML 公钥。

| 私钥文件 | 来源及用途 |
| --- | --- |
| `SdkPrivateKey.xml` | 来自 `hoyo-sdk/rsa/private_key.der`，用于 SDK 凭据解密 |
| `DispatchPrivateKey.xml` | 来自 `parayaya-ns/dispatch-server/server_private_key.der`，用于 Dispatch 正文签名 |
| `DispatchClientPrivateKey.xml` | 来自客户端 Dump，按参考服 `client_public_key.der` 的公开参数匹配；服务端仅派生公钥以加密 Dispatch 正文 |

转换命令为 `pwsh ./tools/Convert-ReferenceKeys.ps1`，只改变容器格式，不生成新密钥或修改参考项目。脚本默认读取 `D:\Games\NexusAnima Game\DUMP\Script_IDA\il2cpp.json`，可用 `-ClientDumpPath` 指定其他 Dump。脚本同时从 SDK、Dispatch 服务端私钥导出 `ABCPatch/assets/sdk_public_key.xml`、`server_public_key.xml`，只包含 Modulus、Exponent。转换后重新编译服务端和 Patch，并在客户端完全退出后更新 `ext.dll`。

## Dispatch

- `GET /query_dispatch` 返回 Base64 protobuf 文本。当前提供 `Server.Region` 对应的单一区服，标题和 SDK 环境由 `RegionTitle`、`SdkEnv` 配置，主、备用详情地址均使用服务器配置生成，不读取请求 Host。默认使用官方 `SdkEnv=0`，由 `AccountPlatNative.dll` 登录。
- `GET /query_gateserver` 返回 JSON：`content` 是客户端公钥分块 PKCS#1 v1.5 加密后的 Base64，`sign` 是原始 protobuf 的 RSA-SHA256/PKCS#1 v1.5 签名 Base64。游戏地址来自 `AdvertiseHost`、`AdvertisePort`，`UseTcp=false` 保持 KCP。响应随启动配置固定，修改配置后需要重启。
- 两个接口均使用 `AbcDumper.Proto` 生成模型与 `AbcDumper.Bin.Serialization` 编码。语义名只写入共享仓库的 `NameTranslation.txt`，不修改 `dump.proto`。版本证据和未实现范围见 [Dispatch 0.75.2](docs/dispatch-0.75.2.md)。
- `Ellen/Http/DispatchEndpoints.cs` 直接初始化共享 `Gateserver` 模型，硬编码 2026-11-27 官服 HAR 的六类热更目录、布尔值及其他网关字段，不依赖外部 JSON。内置版本必须与 `Server.ClientVersion` 一致；下发时填入本服区服、IP、端口、成功码，并将六类目录改为本服 CDN 代理地址。CDN 反代路由也在同一文件中注册。
- 热更统一通过 `http://{AdvertiseHost}:{HttpPort}/cdn/autopatchcn.bhyyjl.com/...` 反向代理，仅允许固定 HTTPS 上游的六类资源目录。支持 GET/HEAD、Range、条件缓存、206/304 和流式传输，不转发 SDK 凭据或 Cookie，也不自动刷新资源快照。Patch 的 `server_url` 应指向同一服务。
- env0 的原生 Passport 登录支持无 `is_crypto` 的双字段 RSA 请求及显式 `is_crypto` 的旧请求；设备检查验证本地有效 Combo 票据。`Ec2b` 字段仍留空，现有网关尚未支持对应的全帧 XOR 派生。客户端仍需使用与参考服 Dispatch 私钥配套的验签公钥。

## Gateway

已验证客户端可通过 KCP 握手并请求 `GetPlayerToken`、`PlayerLogin`。注册集中在 `GatewayRouter.cs`，业务处理器负责反序列化；空应答仅限明确列出的请求。网关记录未注册的命令 ID 和正文长度，不输出票据正文。基础场景已提供服务端处理器，但客户端进场尚未验证。
