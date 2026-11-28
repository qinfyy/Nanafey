# NexusAnima 0.75.2 网关与入场笔记

本页是继续工作的起点。偏移为 Windows 0.75.2 `GameAssembly.dll` 的 RVA，配置来自同批 ChangeList `3133461`。参考服 `parayaya-ns` 是 0.60.0，只参考业务行为，不复制命令号、字段号或测试 NPC。分析使用本地 Dump、`ilspycmd` 和 `out/gateway_probe.py`，不使用 IDA。

## 已确认的入场链路

| 阶段 | 证据 |
| --- | --- |
| 网关登录应答 | `0x4749810` 处理 `PlayerLoginRsp (1)`，普通应答在检查返回码前读取 tag 9 的 `fixed32` 时间与 tag 10 的 `bytes`。tag 10 可以是零长度数组。tag 12 在业务回调中用于 `login_create_role`。 |
| 首登入场 | 实机回调经过 `0x4746060` 的普通登录状态分支。`0x4FC8D50` 分发首登初始化任务，`0x4FCE2A0` 等待各组件完成，`0x4FC0E50` 调用初始化结束回调。`0x4013A50` 会排队加载 `AdvGame`，场景初始化后才查询 `249`。 |
| 重连入口 | `0x4748470 → WaitEnterBattleNotify (107) → 0x474B230` 属于重连状态机。`315` 的 tag 7 为 true 时选择 `AdvGame`，并跳过战斗数据处理。仅发送该通知没有推进普通首登。 |
| 玩家资料初始化 | `PlayerGetBasicInfoRsp (88)` 的 `PlayerBasicInfo` 必须包含 tag 1048。`0x468B0E0` 取出其对象，缺失时在 `0x468B41E` 抛出空引用异常。零长度子消息适用于没有对应记录的玩家。 |
| 图文教程初始化 | 补齐玩家资料后，客户端发送 `GetGraphicsTutorialReq (701)`。客户端泛型请求签名将其与 `GetGraphicsTutorialRsp (702)` 配对。tag 9 是教程列表，tag 12 是返回码。空列表表示当前没有记录。 |
| 网络状态 | `0x4749410` 返回 `RequestPlayerLogin (103)`；`0x4749E80` 返回 `ConnectionCheck (104)`。`0x474A540` 消费 `PlayerHeartBeatRsp (21)` 并更新时间；仅收到心跳不能证明场景已就绪。 |
| 连接报告 | `0x43024A0` 在启用连接检测时约 10 秒发送 `ConnectionReportReq (41)`。`0x43029FD` 增加连接对象 `+0x78` 的待确认计数。`0x4304151` 在收包循环按 `PlayerHeartBeatRsp (21)` 类型匹配，计数归零后暂停连接报告计时。`0x430241B` 的约 20 秒阈值会设置 `+0x68`，外层 `0x474A280` 消费该状态。 |
| SDK 与 UI | `0x4788CA0` 调用 `login_will_enter_game`，回调是 `0x478C2C0`。回调调用的 `0x40F8350` 处理待关闭的 UI，不是场景创建。另一个 `PlayerLoginRsp` 回调 `0x4972880` 属于不同的 UI 入口，不能混用。 |
| 冒险场景查询 | `MonoAdventureGameScene` 的 `0x32A5290` 查询网络状态 `AfterLogin (3)`，满足才发 `GetSceneInfoReq (249)`。`0x39F0460` 的 `BoardPreload` 结束委托属于 `MonoChessGameScene`，不是冒险首登证据。 |
| 场景应答与变更 | `EE394A497A812C52` 在 `0x43BFF80` 注册 `GetSceneInfoRsp` 和 `SceneInfoNotify (242)`；`0x43C0380` 是配对的注销入口。两者回调更新位置版本并将场景交给 `0x43BF2C0`，同场景、同玩法标签会合并，否则入队。应答另外调用 `0x43BF440` 推进队列，通知回调本身不调用它。 |
| 场景对象 | `0x4755DE0` 读取 `SceneInfo` 的场景 ID (tag 12)、玩法标签 (tag 15)、owner UID (tag 5)，本地角色实体 ID 是 `(uid << 32) \| 1`。`0x43BF140` 和 `0x43C0D20` 读取位置版本 (tag 10)。`SceneInfoNotify` 的场景对象是 tag 5。 |
| 空正文 | `0x4975D30` 根据命令创建对应消息对象；正文为零时跳过字段合并，仍返回该对象。不能因空成功包推断客户端没有回调，应该检查回调实际读取的子消息和状态。 |

## 日志与参考服

- `Ellen/logs/nanafey-20261128.log:1537` 附近，2026 年 11 月 28 日 `01:10:04 +08:00` 首次网关登录后收到一批基础查询。`01:10:14 +08:00` 收到空正文的 `41`，旧服务端没有对应路由。
- `01:10:34 +08:00` 才收到 `PlayerHeartBeatReq (10)` 并产生应答，同一时段客户端重新查询网关。这个时间差与连接报告的 20 秒超时吻合。后续重连只记录到 `PlayerLoginRsp`。服务端入队记录只能确认本地提交发送。
- `Ellen/logs/nanafey-20261128.log:1905` 附近，`14:28:24 +08:00` 的会话 `2439973939` 收到网关登录及首登查询，首登应答均入队。此后同一会话持续 `41 → 21`，没有 `249`。这次的客户端 `Player.log` 已走到登录后的 SDK 公告回调。
- `15:23:58 +08:00` 的会话 `2338852884` 将 15 字节的 `88` 交给客户端，实机探针捕获异常返回地址 `0x468B423`，对应 `0x468B41E` 的空引用异常调用。补齐字段后，`15:27:17 +08:00` 的会话 `296357217` 收到 18 字节的 `88`，随后首次发出 `701`，当时网关尚未注册该请求。
- SDK 日志 `OnShowProtocolTimeout` 来自 `ProtocolManager` 的协议协议书弹窗协程，不是 Gateway 场景错误。不要拿这条日志解释心跳和场景超时。
- 0.60.0 参考服在登录完成时创建场景并清掉 `is_modified`。首登等客户端查询；服务端后来改变场景才发 `SceneInfoNotify`。没有证据支持把 `242` 塞进首登响应批次。

## 服务端实现与待验证

- 已有登入存档初始化、基础玩家数据、训练家/精灵/编队、场景快照和移动持久化。初始角色为 Nanafey（配置 ID `1000`），默认场景为 `700`，使用本版场景配置的第 2 个出生点 `(2.42, -1.8985, 41.331)`。
- `GatewayRouter` 已将 `41` 接入玩家心跳处理，已登录会话收到报告即回 `21`。`PlayerLoginRsp` 的成功和失败应答统一携带时间及空 tag 10。重连在新会话的成功应答入队后才替换旧会话。
- 当前网关在 `PlayerLoginRsp (1)` 后仍发送 `315` 的冒险标记。普通首登是否完成取决于组件初始化，不能用 `315` 已发送来判断。
- `PlayerBasicLogic.BuildInfo` 初始化 tag 1048，覆盖初次查询和资料同步。`GatewayRouter` 注册 `701 → 702`。两项改动已完成构建。
- 实机验收按同一 `Conv` 核对 `701 → 702`、`249 → GetSceneInfoRsp`，并确认场景加载和移动请求。仅看到 `701` 或心跳不算完成进场。
- 协议翻译维护 `CmdId/NameTranslation.txt` 与相邻 `AbcConfig/AbcDumper.Proto/NameTranslation.txt`，注释用 `;`。玩法路由集中在 `GatewayRouter.cs`，状态放 `PlayerLogicBase` 组件和 SQLite 玩家存档。
