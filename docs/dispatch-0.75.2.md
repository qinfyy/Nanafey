# Dispatch 0.75.2

输入为 Windows `CNCBWindows0.75.2` 的 `GameAssembly.dll` 与同批 `DUMP`。静态分析使用 `native_probe.py`、Capstone 与 Mono.Cecil，不运行 IDA 或客户端。0.60.0 的 `parayaya-ns` 仅用于 HTTP 封套和密钥格式对照，不用于搬运新版资源字段的 tag。

## 协议身份

| 混淆类型 | NT 名称 | 当前使用的字段 tag |
| --- | --- | --- |
| `B62FCA9B447E245B` | `Dispatch` | `ErrorCode=1`、`Msg=2`、`RegionList=3` |
| `BBE3EDC7E70303AE` | `Region` | `RegionName=1`、`DispatchUrl=2`、`Title=3`、`Msg=4`、`SdkEnv=5`、`BackupDispatchUrl=6` |
| `A956BFAD63581FE9` | `Gateserver` | `ErrorCode=1`、`Ip=2`、`UseTcp=4`、`RegionName=8`、`Port=13`、`Msg=14` |

区服列表的写入器 RVA 为 `0x4864110`，读取器为 `0x4863F30`；区服条目写入器为 `0x4249630`、读取器为 `0x4249A90`。列表中的区服条目是 tag 3 的普通 length-delimited 嵌套消息，无额外类型 ID。标题和区服标识由登录 UI 的字段访问确认；SDK 环境读取路径为 RVA `0x4783920`。`DispatchUrl` 延续旧版 tag 2，当前网络查询部分被虚拟化，未完整恢复其调用体。

网关详情写入器 RVA 为 `0x40D1530`，读取器为 `0x40D0940`。RVA `0x4740160` 检查 `+0x48` 的 IP 字符串是否为空；连接路径 RVA `0x473DBA0` 取 `+0x48` IP、`+0xC8` 端口、`+0xE2` 传输标志，将标志异或 1 后交给 RVA `0x473DF30`。该调用的传输枚举明确为 `Tcp=0`、`Kcp=1`，因此 `UseTcp=false` 对应 KCP。

RVA `0x4743970` 读取网关 JSON 的 `content`、`sign`，Base64 解码后分别调用 RVA `0x4CD0070` 解密、`0x4CD04E0` 验签，再解析 `Gateserver`。验签使用 SHA-256 和 PKCS#1 v1.5；签名对象是解密后的 protobuf 正文，不是密文或 Base64 字符串。

## 编码与边界

正文由共享生成模型和 `AbcProtoSerializer.Serialize` 输出。共享序列化层按 CLR 字段特征应用 XOR，复用读写对称的转换；仅变换实际编码的字段，不补写缺省零值。本次 Dispatch 使用的字段未发现额外 XOR，未引入全局 wire 变换。原 schema 中的 fixed32 及未知字段声明保持不变。

`Ellen/Keys` 只存 `RSAKeyValue` XML 私钥。`tools/Convert-ReferenceKeys.ps1` 转换参考服的服务端私钥，并从客户端 Dump 提取与参考服客户端公钥配套的私钥。服务端使用 .NET `RSA.FromXmlString` 直接加载，从客户端私钥派生公钥，执行 PKCS#1 v1.5 分块加密和 SHA-256 签名。加密分块长度为模数字节数减 11，不固定为 245 字节。当前客户端密钥为 2048 位，参考服签名密钥为 512 位；转换脚本从签名私钥导出 XML 公钥到 `ABCPatch/assets/server_public_key.xml`，供 Patch 替换客户端验签公钥。

客户端密钥初始化 RVA 为 `0x4CD0000`，私钥来自字符串槽 VA `0x18231FB78`。转换时比较其公有的 Modulus、Exponent，与参考服客户端公钥一致才保存私钥，因此派生的加密公钥适用于当前客户端；这不代表官方服务端验签公钥与本服签名匹配。

服务器固定下发配置中的一个区服，不根据查询参数改变客户端版本、区服或密钥。协议和密钥在路由注册时预编码检查，失败会阻止监听；不会将异常文本写入协议响应。主、备用区服详情地址均指向本服。官服抓包的 SDK 环境为 `0`，本服使用 `AccountPlatNative.dll` 的 env0 登录链路。

## 热更快照

来源为 `127.0.0.1_2026_11_27_20_48_35.har` 中官服 `query_gateserver` 的成功响应（条目 212）。使用客户端 XML 私钥分块解密，再由 `AbcProtoSerializer` 读取；没有复用 0.60.0 的字段编号。快照硬编码于 `Ellen/Http/DispatchEndpoints.cs`，直接初始化共享 `Gateserver` 模型，不读取或复制外部 JSON；CDN 反代实现在同一文件。启动时校验内置版本与 `Server.ClientVersion` 一致；NT 字段变化由编译器检查。

快照六类目录均以前缀 `https://autopatchcn.bhyyjl.com/` 开始；下发前统一改写为本服 `/cdn/autopatchcn.bhyyjl.com/...`，客户端经 Nanafey 流式反向代理读取版本清单及资源。不为热更增加 Patch hook，也不依赖 `MakeInitialUrl`；只使用 Gateserver 中下发的地址。上游固定为该主机的 HTTPS 443，只允许六类资源路径，重定向仍需满足相同白名单；不实现任意地址代理。

| NT 字段 | tag | CDN 路径 |
| --- | --- | --- |
| `ResourceUrl` | 5 | `resource/v0.75_live/3173154_Release_3ed6c524a3` |
| `IFixUrl` | 9 | `ifix/v0.75_live/3172780_a978cec7f5` |
| `DesignDataUrl` | 15 | `design_data/v0.75_live/3172487_ebaffb967f` |
| `AudioUrl` | 1463 | `audio/v0.75_live/3016146_b7dbfde7c5` |
| `VideoUrl` | 1786 | `video/v0.75_live/3016181_fbfedf3897` |
| `IniUrl` | 1992 | `ini/v0.75_live/3172780_0cbaade1cd` |

这些是同一次成功响应中的不同资源版本，不应强行改成相同 ChangeList，也不能与历史 `3133461` 分析合同混用。服务端不请求官方网关、不自动刷新快照；资源版本变化时需一并更新 C# 快照及对应分析数据并重新构建。当前未验证 CDN 可达性或客户端热更结果。

官服四个非传输布尔开关为 true：`B02FC759D25EE654/tag3`、`E9720463D169FE77/tag6`、`A8EF36EF206CE4AF/tag679`、`FDE7904D098AEC95/tag1042`。其余布尔值均为 false，包括 `UseTcp`。未知语义保留混淆名，不借用旧版本名称。其中 `E9720463D169FE77` 在 RVA `0x473FC90` 参与 `ResourceUseServer` 的值选择。

快照还保留 `AD65525DE9DDC385/tag1760=8`、四个协议页面、助手页面模板、无资格提示文本，以及非 null 的 `E6850B8DBC1CFD83/tag1864` 空配置对象。其他数值、字符串及列表保持抓包的零值或空值；下发时覆盖本服身份、地址、成功码及 CDN 代理前缀。

## 原生 SDK env0

`AccountPlatNative.dll` 中 RVA `0x393ED0` 按类型选择两份 SPKI PEM，经 RVA `0x138160` 复制到 SDK 的 `std::string`。Patch 从唯一 `E8 ?? ?? ?? ?? 41 89 BF` 调用点解析该复制函数，使用客户端原有分配器复制替换后的 URL 和本服 SDK 公钥。类型 0 使用 RVA `0x6CF820` 的 1024 位公钥，类型 1 使用 RVA `0x6CF660` 的 2048 位公钥。识别使用实际 SPKI PEM 的 Base64 前缀，不能直接匹配 XML Modulus 的 Base64：DER 包装造成编码对齐不同，1024 位 PEM 中不会出现 `w73pHTzBzdwGIZv75LSU/mCa`。实际替换时输出 `[Account] Replaced native SDK public key`；仅有 hooks installed 日志不能证明替换成功。SDK asset 仍是 XML，`account.rs` 使用 `quick-xml` 在运行时读取并转换为 SPKI PEM，`security.rs` 共用同一份 XML 常量，不使用构建脚本生成 PEM。

配置初始化 RVA `0x106420` 将 `loginUrl` 配为 `/account/ma-cn-passport/app/loginByPassword`。RVA `0x34D9B0` 使用该地址，账号和密码均按类型 0 的公钥加密，不附加 `is_crypto`；RVA `0x3483C0` 的旧流程仅加密密码，并显式设置 `is_crypto=true`。服务端按该字段是否存在区分请求，不尝试将解密失败的密文作为明文账号。底层 RSA/PKCS#1 和 Base64 保持原样，不覆盖为明文。

原生钩子按照 SRRedirector 的等待方式，在 GameAssembly 钩子完成、其他线程恢复后启动独立 Account 线程，每 200ms 检查一次 `AccountPlatNative.dll`，发现后扫描并安装钩子，保留到进程结束。不再依赖 `GetProcAddress` 导出解析触发；等待、发现 DLL、安装成功或失败分别记录日志。设备检查 `/abc_cn/combo/granter/login/checkDeviceLimit` 验证本服 Combo 票据、过期时间、产品和区服，不无条件放行。以上为静态证据和实现，尚未运行客户端验证。

SDK 的内置 curl 设置 URL 的三个调用点为 RVA `0x2EFA9A`、`0x2F2A7C`、`0x2F4BBD`，均将 `EDX=10002` 传入 RVA `0x41D2B0`。`va_list` 转发到 RVA `0x427060`，URL 分支 `0x427ECD` 经 `0x42CA40` 复制字符串。Patch 在该原生 SDK 入口再次改写 SDK/Dispatch URL，覆盖加载阶段已经缓存的地址；不钩游戏热更，不把回调对象当字符串，也不改请求体。

### Ec2b 差异

`B7C6BF80486E0E2A/tag1306` 在官服响应中是解码后以 `Ec2b` 开始的 Base64 文本，不是可直接循环异或的原始 key。RVA `0x473FAD3..0x473FC10` 对非空字段分配 4096 字节数组，经 RVA `0x41281F0` 派生后安装到游戏收发回调，同时传给原生网络层。回调 RVA `0x474B690` 按数组长度循环 XOR。

现有网关按明文游戏帧处理，尚未接入 Ec2b 派生，因此该字段明确留空；启动时拒绝非空值，以免客户端启用 XOR 而服务器仍按明文解析。不能据此宣称 Gateserver 与官服逐字段完全相同。Socket/KCP 底层没有改动。

## KCP 握手

Windows 0.75.2 的原生连接入口 RVA `0x3BF200` 在 `0x3BF39E..0x3BF3D1` 写入 20 字节初始控制包，按大端解析为 `[0xFF, 0xFF, 0, 0xFF, 0xFFFFFFFF]`。第二项是客户端的初始占位值，不是服务端已分配的会话号，不能套用 `Conv=0` 的判断。控制包结构与收发字节序保持不变，只修正网关对初始请求的校验。

客户端在 `0x3BFCAE..0x3BFD80` 检查响应头 `0x145` 和尾 `0x14514545`，从偏移 `+4`、`+8` 读取大端会话号和 Token，随后以这两个值初始化 KCP。服务端响应仍为 `[0x145, 分配的 Conv, 分配的 Token, 请求 Data, 0x14514545]`，不回显初始占位会话号，也不改 KCP 数据段的小端编码。

原生 KCP 输入器 RVA `0x720C40` 要求至少 28 字节，在 `0x720D40..0x720DAF` 依次读取小端 Conv、Token、cmd、frg、wnd、ts、sn、una、len，布局与现有 `Kcp` 项目一致。游戏帧读取器 RVA `0x49760F0` 在 `0x4976276`、`0x4976438` 分别检查大端头 `0x75CCB4FB`、尾 `0x4BBD7FD7`；命令号、头长度、正文长度位于 `+4`、`+6`、`+8`，固定开销 16 字节，与 `NetPacket` 一致。以上均为当前客户端的静态证据，不代表后续登录及玩法协议已经联调通过。

`appsettings.Development.json` 启用 Debug，并将 ASP.NET Core、EF Core 的日志下限设为 Warning；有效握手及握手响应使用 Information，非法初始握手的 Debug 日志包含三个控制字段，不记录登录票据或游戏正文。

## 本轮验证

- 在 Nanafey 仓库执行 `dotnet build Nanafey.slnx -c Release --no-restore -p:OutDir=D:/il2cpp/HNA/Nanafey/out/hardcoded-dispatch-build/`，零警告、零错误；同时编译共享 Proto 与 CmdId。
- 热更快照随 C# 编译进入程序集，不再向输出目录复制 `dispatch/` JSON；未覆盖客户端文件。
- 检查生成模型中的 NT 名称与原始 tag，确认 `dump.proto` 无差异。
- 按要求未运行测试、服务端或客户端，未执行 HTTP 联调；构建成功不等于客户端连接已经验证。
- KCP 握手修复执行 `dotnet build Nanafey.slnx -c Release --no-restore -p:OutDir=D:/il2cpp/HNA/Nanafey/out/kcp-handshake-build/`，零警告、零错误；未替换运行中的程序，也未改动 Patch、Socket 或 KCP 底层。
