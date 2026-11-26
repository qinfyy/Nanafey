// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MazePuzzleSwitchHandRow : ExcelRowBase
{
    [HsrField(Order = 5)] public uint[] SwitchHandID = [];
    [HsrField(Order = 10)] public JMMACJPIGDN[] ControllerListID = [];
    [HsrField(Order = 4)] public uint[] GroupIDList = [];
    [HsrField(Order = 7)] public string ColliderPath = "";
    [HsrField(Order = 6)] public JMMACJPIGDN[] CoinPropID = [];
    [HsrField(Order = 11)] public uint[] ChestID = [];
    [HsrField(Order = 1)] public uint PlaneID;
    [HsrField(Order = 8)] public bool BanRocketPunch;
    [HsrField(Order = 3)] public bool IsRaid;
    [HsrField(Order = 9)] public bool BanJoyStick;
    [HsrField(Order = 2)] public uint FloorID;
    [HsrField(Order = 0)] public uint SwitchID;
    public override uint GetId() => unchecked((uint)(SwitchID));
}
