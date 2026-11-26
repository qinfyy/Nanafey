// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AdventurePlayerRow : ExcelRowBase
{
    [HsrField(Order = 4)] public string PlayerJsonPath = "";
    [HsrField(Order = 3)] public string PlayerPrefabPath = "";
    [HsrField(Order = 6)] public uint[] MazeSkillIdList = [];
    [HsrField(Order = 5)] public string DefaultAvatarHeadIconPath = "";
    [HsrField(Order = 2)] public HsrTextId PlayerName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint AvatarID;
    public override uint GetId() => unchecked((uint)(ID));
}
