// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightCampConfigRow : ExcelRowBase
{
    [HsrField(Order = 4)] public string ShowPicPath = "";
    [HsrField(Order = 8)] public uint[] BattleAreaList = [];
    [HsrField(Order = 7)] public uint[] MonsterList = [];
    [HsrField(Order = 3)] public string IconPath = "";
    [HsrField(Order = 6)] public HsrTextId CampName;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint InitialRandomCode;
    [HsrField(Order = 2)] public uint IfRandomEnabled;
    [HsrField(Order = 9)] public uint BossBattleArea;
    [HsrField(Order = 5)] public HsrTextId CampDesc;
    public override uint GetId() => unchecked((uint)((int)ID));
}
