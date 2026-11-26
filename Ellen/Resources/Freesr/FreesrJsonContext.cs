using System.Text.Json.Serialization;

namespace Ellen.Resources.Freesr;

// 使用源码生成的 STJ 元数据支持 NativeAOT 下的 Freesr 导入。
[JsonSerializable(typeof(FreesrCalyxData))]
[JsonSerializable(typeof(FreesrBattleConfig))]
[JsonSerializable(typeof(List<FreesrCalyxLightcone>))]
public partial class FreesrJsonContext : JsonSerializerContext;
