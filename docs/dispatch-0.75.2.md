# Dispatch 0.75.2

输入为 Windows `CNCBWindows0.75.2` 的 `GameAssembly.dll` 与同批 `DUMP`。静态分析使用 `native_probe.py`、Capstone 与 Mono.Cecil，不运行 IDA 或客户端。0.60.0 的 `parayaya-ns` 仅用于 HTTP 封套和密钥格式对照，不用于搬运新版资源字段的 tag。

## 协议身份

| 混淆类型 | NT 名称 | 当前使用的字段 tag |
| --- | --- | --- |
| `B62FCA9B447E245B` | `Dispatch` | `ErrorCode=1`、`Msg=2`、`RegionList=3` |
| `BBE3EDC7E70303AE` | `Region` | `RegionName=1`、`DispatchUrl=2`、`Title=3`、`Msg=4`、`SdkEnv=5` |
| `A956BFAD63581FE9` | `Gateserver` | `ErrorCode=1`、`Ip=2`、`UseTcp=4`、`RegionName=8`、`Port=13`、`Msg=14` |

区服列表的写入器 RVA 为 `0x4864110`，读取器为 `0x4863F30`；区服条目写入器为 `0x4249630`、读取器为 `0x4249A90`。列表中的区服条目是 tag 3 的普通 length-delimited 嵌套消息，无额外类型 ID。标题和区服标识由登录 UI 的字段访问确认；SDK 环境读取路径为 RVA `0x4783920`。`DispatchUrl` 延续旧版 tag 2，当前网络查询部分被虚拟化，未完整恢复其调用体。

网关详情写入器 RVA 为 `0x40D1530`，读取器为 `0x40D0940`。RVA `0x4740160` 检查 `+0x48` 的 IP 字符串是否为空；连接路径 RVA `0x473DBA0` 取 `+0x48` IP、`+0xC8` 端口、`+0xE2` 传输标志，将标志异或 1 后交给 RVA `0x473DF30`。该调用的传输枚举明确为 `Tcp=0`、`Kcp=1`，因此 `UseTcp=false` 对应 KCP。

RVA `0x4743970` 读取网关 JSON 的 `content`、`sign`，Base64 解码后分别调用 RVA `0x4CD0070` 解密、`0x4CD04E0` 验签，再解析 `Gateserver`。验签使用 SHA-256 和 PKCS#1 v1.5；签名对象是解密后的 protobuf 正文，不是密文或 Base64 字符串。

## 编码与边界

正文由共享生成模型和 `AbcProtoSerializer.Serialize` 输出。共享序列化层按 CLR 字段特征应用 XOR，复用读写对称的转换；仅变换实际编码的字段，不补写缺省零值。本次 Dispatch 使用的字段未发现额外 XOR，未引入全局 wire 变换。原 schema 中的 fixed32 及未知字段声明保持不变。

`Ellen/Keys` 只存 `RSAKeyValue` XML 私钥。`tools/Convert-ReferenceKeys.ps1` 转换参考服的服务端私钥，并从客户端 Dump 提取与参考服客户端公钥配套的私钥。服务端使用 .NET `RSA.FromXmlString` 直接加载，从客户端私钥派生公钥，执行 PKCS#1 v1.5 分块加密和 SHA-256 签名。加密分块长度为模数字节数减 11，不固定为 245 字节。当前客户端密钥为 2048 位，参考服签名密钥为 512 位；转换脚本从签名私钥导出 XML 公钥到 `ABCPatch/assets/server_public_key.xml`，供 Patch 替换客户端验签公钥。

客户端密钥初始化 RVA 为 `0x4CD0000`，私钥来自字符串槽 VA `0x18231FB78`。转换时比较其公有的 Modulus、Exponent，与参考服客户端公钥一致才保存私钥，因此派生的加密公钥适用于当前客户端；这不代表官方服务端验签公钥与本服签名匹配。

服务器目前固定下发配置中的一个区服，不根据查询参数改变客户端版本、区服或密钥。协议和密钥在路由注册时预编码检查，失败会阻止监听；不会将异常文本写入协议响应。未确认的资源 URL、功能开关和其他字段保持默认值，因此不能据此宣称客户端资源检查或游戏登录已完成。

## 本轮验证

- 在 Nanafey 仓库执行 `dotnet build Nanafey.slnx -c Release --no-restore`，零警告、零错误。
- 在 AbcConfig 仓库执行 `dotnet build AnimeSDK.slnx -c Release --no-restore`，零警告、零错误。
- 检查生成模型中的 NT 名称与原始 tag，确认 `dump.proto` 无差异。
- 按要求未运行测试、服务端或客户端，未执行 HTTP 联调；构建成功不等于客户端连接已经验证。
