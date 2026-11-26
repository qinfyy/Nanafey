// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class BattleEventDataRow : ExcelRowBase
{
    [HsrField(Order = 4)] public string LevelAreaPrefab = "";
    [HsrField(Order = 2)] public string Config = "";
    [HsrField(Order = 3)] public string Prefab = "";
    [HsrField(Order = 7)] public uint[] SkillIDList = [];
    [HsrField(Order = 6)] public string BasePoint = "";
    [HsrField(Order = 5)] public string BEActionBarPrefab = "";
    [HsrField(Order = 8)] public bool IsSPReserved;
    [HsrField(Order = 0)] public uint BattleEventID;
    [HsrField(Order = 1)] public uint BelongAvatarID;
    public override uint GetId() => unchecked((uint)(BattleEventID));
}
