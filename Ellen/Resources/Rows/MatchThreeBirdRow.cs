// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MatchThreeBirdRow : ExcelRowBase
{
    [HsrField(Order = 5)] public string ModelPath = "";
    [HsrField(Order = 6)] public string FaceMat = "";
    [HsrField(Order = 12)] public string IconPath = "";
    [HsrField(Order = 11)] public string ImagePath = "";
    [HsrField(Order = 13)] public bool IsShow;
    [HsrField(Order = 7)] public uint DefaultEmo;
    [HsrField(Order = 9)] public uint DrawEmo;
    [HsrField(Order = 2)] public uint SkillID;
    [HsrField(Order = 3)] public HsrTextId BirdName;
    [HsrField(Order = 4)] public HsrTextId BirdDesc;
    [HsrField(Order = 1)] public uint UnlockLevel;
    [HsrField(Order = 8)] public uint WinEmo;
    [HsrField(Order = 10)] public uint LoseEmo;
    [HsrField(Order = 14)] public uint GuideID;
    [HsrField(Order = 0)] public uint BirdID;
    public override uint GetId() => unchecked((uint)(BirdID));
}
