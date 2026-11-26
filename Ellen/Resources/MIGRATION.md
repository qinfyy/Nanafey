# Data 层 bytes 实验版

前轮表迁移集中在 `Common/Data`。本次继续修改服务端 Data 层、增加独立验证工具，并扩展 `D:\Il2Cpp\AnimeSDK` 的 Core/DesignData；没有继续修改项目引用或 Data 层外的业务调用方。

## 结构

- `ResourceManager.LoadGameData(gameDirectory)` 使用 SDK 的 `HsrDesignDataVfs.OpenGame` 直接打开游戏资源。
- `ResourceManager.LoadExcel` 按 Example 的流程自动发现 `HsrTable`、加载全部表、建立本轮 Catalog，再执行 `OnLoad`、`OnFinalize`、`Validate`；生命周期失败恢复旧 Catalog。
- `GameTableCatalog.Instance` 替代旧 `GameData`。按表类型查询，不保留旧全局字典兼容层。
- `ExcelTableBase<TRow>` 与 `ExcelRowBase` 采用 Example 的容器和生命周期设计。重复 ID 使用 `GetRowsById`，不会静默覆盖。
- `Excel/Rows` 保留原生字段名、枚举值及完整二进制列，使用 `HsrField.Order` 标注读取次序。TextID、FixPoint 分别使用 SDK 的 `HsrTextId`、`HsrFixPoint`。
- 表路径来自 4.7.51 原生静态初始化和加载函数，包括新增分片；不沿用旧 JSON 文件名单猜测路径。

旧 Excel JSON 模型、Config 模型和加载函数已注释。新的 Scene bytes 模型与加载器位于 `Config/Scene/Models`、`SceneSchemas`、`SceneLoader`、`SceneCatalog`。Rogue 系列表暂时整体注释。Custom、Freesr 代码保留，仅移除 MemoryPack 元数据；Custom 仍使用 JSON。

`ResourceCache`、快照和 MemoryPack 格式器已删除，没有缓存读取、生成或回退路径。原生运行时派生缓存不属于 bytes，未移植进 Row。

## Scene 与分层

- `AnimeSDK.HSR.DesignData.Core`：通用 unsigned 类型编号分派、完整继承 body、Reader/Writer/Serializer、Schema/Registry。不引用服务端或场景模型。
- `AnimeSDK.HSR.DesignData`：`HsrConfigReader` 将 `Config/...json` 转为 `BakedConfig/Config/...bytes`，支持 layout/partial 后缀；打开独立资源流，要求完整消费并补充路径/偏移诊断。不加载业务 Catalog，不缓存 Config。
- 服务端：308 个原生 Scene 及依赖类型、4.7.51 分派编号、特殊值编码配置，以及 Floor/Group/Dimension 关联和 Catalog 发布。

`ResourceManager.LoadGameData` 按 VFS -> Excel -> Scene -> Custom 执行。Scene 请求来自 `MazePlaneExcel.FloorIDList`，Floor 根类型为 `RtLevelFloorInfo`；Group 根类型为 `RtLevelGroupInfoBase`。读到完整候选结果后再赋给 `GameTableCatalog.Instance.Scenes`，总体失败恢复之前的 Catalog 与 IsLoaded。

`SceneFloor.Groups` 按 **GroupInstanceList 的原始数组下标** 索引，不按 ID。实包存在同 ID 的不同 Dimension 变体，`GetGroupsByID(id)` 返回全部实例；`GetDimensionGroups(dimensionID)` 使用原生 GroupIndexList。保留变换和 GroupInstanceCommonMap，不猜测文件名后缀，不覆盖重复 ID，也不在跳过删除实例后重排下标。

默认严格加载，只有显式 `AllowPartialGroups` 才允许保留成功 Group 并记录失败路径、ID、原始下标和原因。实验性 LoadGameData 入口显式开启该选项并打印汇总；调用方应检查 `Scenes.GroupsComplete/Failures`。Floor 校验错误与取消始终失败，不回退旧 JSON。

## 验证

使用 ILSpy 查看 DummyDll，并通过 ProtoDumper 的 `native_probe`/Capstone 核对原生读取顺序与路径。分析 RVA 仅用于重建，没有写入运行时加载逻辑。

针对 4.7.51 的独立表层验证：168 张表、284 个已安装分片、280,116 行通过读取及文件尾部校验。空表只能验证表头和尾部。`BinaryTable.Verified` 只启用本轮已验证表。

验证工程直接链接本轮表源码和 SDK，未修改 Common 项目引用，也未证明整个服务端能够构建或运行。旧调用方仍引用已删除的 `GameData`、缓存接口及旧行类型，后续需另行迁移。原 MemoryPack 包引用暂留在未修改的项目文件中。

Scene 4.7.51 实包验证：730/730 Floor、30,930/30,930 不同 Group 文件完整消费并通过稳定往返；实际 SceneLoader 构建 730 Floor / 30,930 Group 实例 / 0 失败。往返不等于原始 bytes 相同，默认值、空集合和存在位可以规范化。没有重新打包或覆盖客户端文件。

`tools/SceneVerify` 直接链接生产 Scene 源码与 MazePlane 表，并引用 SDK。Release 合成测试覆盖 Dimension/重复 ID、部分加载和失败保留旧结果、取消、Floor 错误、未知多态分派、DynamicFloat/JsonEnum 独立字节向量。SDK Release 构建通过，101 项回归通过、1 项因符号链接权限跳过，真实 Excel 样本通过。Common Release 构建仍有 69 个错误，位于旧 Database 对 GameData 和旧 Excel 模型的业务调用，另有 2 个既有 MySqlConnector 包安全警告；本轮 Data/Scene 没有构建错误，不表示整个服务端已恢复运行。

```powershell
dotnet run --project tools/SceneVerify -c Release
dotnet run --project tools/SceneVerify -c Release -- D:/Games/StarRail/StarRail_4.7.51 --catalog
```

## 暂停项

- `GridFightConstValueExcel`：DynamicValue 使用特殊联合编码，不能按普通存在位对象读取，暂不启用。
- `CakeCatchConstValueCommonExcel`、`DialogueDynamicContentExcel`、`DialogueEventExcel`、`GridFightGenderOverrideExcel`、`TrainPartyDynamicConfigExcel`：尚未找到明确对应的原生表，保留旧源码注释，不编造映射。
- 原表的业务派生属性、关联处理未迁移；目前 Row 生命周期为空实现。旧服务端场景业务没有自动适配新 SceneCatalog。
- Navmap、Region、LevelGraph 仅保留路径与 NotRequested 状态。TaskConfig、AISelector、TargetSeqOperation/TargetEvaluator、BaseSortConfig 完整分派未恢复，根对象和嵌套字段均明确拒绝。已恢复 SOTask 不等于全部任务可用；AdventureAbility、Character、SummonUnit 的完整 Config 功能未迁移。
- JsonEnum 只保留 Category/Value 两个编号，名称定义未加载；DynamicFloat 保留常量/表达式编码，不执行表达式。
- 本轮未修改业务启动调用或连接运行中的游戏进程。更完整的 SDK 分层和原生 RVA 依据见 `D:\Il2Cpp\AnimeSDK\docs\hsr-config-scene.md`。

查询示例：

```csharp
ResourceManager.LoadGameData(gameDirectory);
var avatars = GameTableCatalog.Instance.GetTable<AvatarConfigExcel>();
var avatar = avatars.GetRowById(1001u);
var floor = GameTableCatalog.Instance.Scenes.Floors[new(10000, 10000000)];
var variants = floor.GetGroupsByID(7);
var dimensionGroups = floor.GetDimensionGroups(1002);
```

无参入口要求设置 `HSR_GAME_PATH`，不再把服务端 JSON 资源目录当作游戏目录。
