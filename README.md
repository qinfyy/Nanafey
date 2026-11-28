# Nanafey

Nanafey 是面向《崩坏：因缘精灵》的协议研究与本地服务端项目。当前服务端以 Windows 客户端 `CNCBWindows0.75.2` 为目标。

## 功能与进度

- [x] SDK 登录
- [x] 游戏进门

## 环境与依赖

- .NET 10 SDK。

## 快速上手

### 1. 构建

在仓库根目录执行以下命令。

```powershell
dotnet build Nanafey.slnx
```

需要发布到独立目录时，从根目录执行以下命令。

```powershell
dotnet publish Ellen/Nanafey.csproj -c Release -o ./publish/Nanafey
```

### 2. 配置

配置文件位于 [Ellen/appsettings.json](Ellen/appsettings.json)。下表列出连接和本地调试常用的配置项。

| 配置项 | 默认值 | 用途 |
| --- | --- | --- |
| `Server:HttpPort` | `21000` | HTTP 监听端口，也是调度和热更对外 URL 使用的端口 |
| `Server:GamePort` | `23301` | 本机 UDP/KCP 监听端口 |
| `Server:AdvertiseHost` | `127.0.0.1` | 调度下发的客户端可达地址。跨设备连接时填局域网地址或域名 |
| `Server:AdvertisePort` | `23301` | 调度下发的 UDP/KCP 端口 |
| `Server:ClientVersion` | `CNCBWindows0.75.2` | 必须与 Dispatch 当前的内置快照相符 |
| `Server:SdkEnv` | `0` | 区服下发的 SDK 环境 |
| `GameData:GameDirectory` | `D:\Games\NexusAnima Game` | 本机客户端目录 |
| `Database:Path` | `save/Nanafey-v2.db` | SQLite 文件路径，默认相对于服务内容根目录 |
| `Account:AutoCreate` | `true` | 首次登录时自动创建账号 |
| `Account:VerifyPassword` | `true` | 校验本地密码 |
| `Account:AccountEncryption` | `true` | 按 SDK 请求格式解密账号。设为 `false` 时直接读取账号字段，密码仍按原规则处理 |
| `GameMaster:ApiKey` | 空 | 为空时 HTTP GM 仅允许本机访问 |

SQLite 的 `users` 表保存账号，`players` 表保存玩家身份和 `Ellen/Database/PlayerSaveData.proto` 定义的 BLOB。启用密码校验时本地密码以明文存储，请使用独立的测试账号与密码。SDK 和 Dispatch 使用 `Ellen/Keys` 中的 RSA XML 私钥。

### 3. 启动

从仓库根目录运行服务端。

```powershell
dotnet run --project Ellen/Nanafey.csproj
```

发布版从发布目录运行 `dotnet Nanafey.dll`。默认 HTTP 端口为 `21000`，游戏网关使用 `23301/UDP`。开发环境的 Debug 日志配置位于 `Ellen/appsettings.Development.json`，从源码启动时日志写入 `Ellen/logs`。

## GM

本机访问 `GET /api/gm?content=help` 查看命令。设置 `GameMaster:ApiKey` 后通过 `Authorization: Bearer <密钥>` 或 `access_token` 提供凭据，两者择一。

## 免责声明

1. 本项目仅供计算机网络通信协议分析、逆向工程技术研究以及个人学习交流使用。
2. 本项目不包含任何商业游戏的专有受版权保护资产（如音频、模型、贴图及客户端二进制文件）。
3. 请勿将本项目用于任何形式的商业用途或侵犯第三方版权持有者权益的活动。

## 贡献

开发时，如果您使用 Vibe Coding 进行开发，请让 Agent 遵守各 AGENTS.md 中的开发约定

## 许可

许可信息见 [LICENSE.txt](LICENSE.txt)。
