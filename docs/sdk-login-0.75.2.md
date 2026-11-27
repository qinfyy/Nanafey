# SDK 登录 0.75.2

## 现象

已有客户端日志记录 HoYoPass 密码登录成功，随后打开官方账号认证网页。服务端收到 Passport 登录、SToken 校验和 Combo 登录，但没有区服详情请求；本地数据库也记录了 Combo 票据签发。这一阶段卡在登录后的账号状态检查，没有证据表明是 RSA 凭据解密失败或 KCP 握手失败。

官方网页无法验证 Nanafey 签发的本地票据。重定向该网页或取消本地票据校验，都不能修复 SDK 收到的账号状态。

## 静态依据

输入为本地 0.75.2 的 `GameAssembly.dll` 和 `DummyDll`，使用 Mono.Cecil 与 Capstone 分析，没有使用 IDA。

- 游戏 RVA `0x4782440` 经 RVA `0x54AD390` 检查 SDK 实名状态；返回 false 时调用 RVA `0x54AD4A0`，发送 `login_bind_real_name`。
- RVA `0x54AD390` 发送 `login_is_account_real_name`，将返回字符串与 `true` 比较。
- `MiHoYo.SDK.AccountManager.E3A096694008EA16`，RVA `0x7E0D7A0`，在 `AccountModel.identity_card`（`+0x48`）或 `realname`（`+0x40`）任一非空时返回 true。本地 Passport 和 Shield 原先都将这两个字段置空；`realname_info.required=false` 不能替代这项账号模型检查。
- 海外绑定路径 RVA `0x7DC0EF0` 将当前 uid 和 token 附加到配置的认证地址并打开网页。实际日志中的地址是官方域名，本服票据在该网页上无效。
- Passport `getConfig` 原先返回 HTTP 404。RVA `0x7EE7640` 的 `MiHoYo.SDK.PassportConfig` 读取可选布尔字段 `age_gate_enabled`；它与 Shield 的 `enable_age_gate` 是不同配置。

## 响应修正

Passport 与 Shield 使用相同的非空本地兼容标记 `Nanafey` 和掩码身份字符串。这些标记不是真实个人资料，也不表示通过官方身份认证。密码校验、令牌有效期和数据库会话校验保持不变。

`/{product}/account/ma-passport/api/getConfig` 支持 GET 和 POST，返回 `data.age_gate_enabled=false`，与本服 SDK 配置保持一致。

已执行 Release 编译，零警告、零错误。按要求没有运行客户端登录、HTTP 联调或游戏测试，也没有修改正在运行的进程。当前服务需要重新编译并重启，客户端重新登录以刷新缓存的账号信息；游戏包实现不属于本次修改。
