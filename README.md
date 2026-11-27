# Nanafey

NexusAnima 服务端框架。UDP Socket、KCP 会话和监听逻辑沿用原项目；网关只提供封包和处理器注册，没有注册游戏消息。Dispatch 已提供区服列表与区服详情。旧 SR 玩法源码保留为参考，不编入服务。

- 协议项目直接引用同级 `AbcConfig` 仓库。客户端目录在 `Ellen/appsettings.json` 的 `GameData` 下配置。
- 构建时，`CmdId.Build` 从 `CmdId/CmdIds.txt` 生成 `Nanafey.Protocol.CmdId : ushort`，用于网关注册和日志；更新命令表后重新构建即可，服务运行时无需该文件。
- SDK 使用 `abc_cn`、`abc_global` 和 `abc` 路由，账号密码及令牌由本地身份系统处理。SDK、Dispatch RSA 均使用 .NET 原生 `RSA.FromXmlString`，直接读取 `Ellen/Keys` 中的 XML 私钥。
- SQLite 默认使用 `Ellen/save/Nanafey.db`。账号数据存入 `users`，玩家存档以 protobuf BLOB 存入 `players`。旧 `.save` 文件不迁移。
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

- `GET /query_dispatch` 返回 Base64 protobuf 文本。当前提供 `Server.Region` 对应的单一区服，标题和 SDK 环境由 `RegionTitle`、`SdkEnv` 配置，详情地址使用服务器配置生成，不读取请求 Host。
- `GET /query_gateserver` 返回 JSON：`content` 是客户端公钥分块 PKCS#1 v1.5 加密后的 Base64，`sign` 是原始 protobuf 的 RSA-SHA256/PKCS#1 v1.5 签名 Base64。游戏地址来自 `AdvertiseHost`、`AdvertisePort`，`UseTcp=false` 保持 KCP。响应随启动配置固定，修改配置后需要重启。
- 两个接口均使用 `AbcDumper.Proto` 生成模型与 `AbcDumper.Bin.Serialization` 编码。语义名只写入共享仓库的 `NameTranslation.txt`，不修改 `dump.proto`。版本证据和未实现范围见 [Dispatch 0.75.2](docs/dispatch-0.75.2.md)。
- 当前只提供区服发现与网关地址，不提供资源更新清单、资源托管或游戏登录包。客户端需使用与参考服 Dispatch 私钥配套的验签公钥；原版官方公钥不能验证本服签名。
