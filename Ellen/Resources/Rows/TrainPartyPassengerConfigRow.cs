// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class TrainPartyPassengerConfigRow : ExcelRowBase
{
    [HsrField(Order = 6)] public string MiniIconPath = "";
    [HsrField(Order = 5)] public string AvatarRoundIconBgPath = "";
    [HsrField(Order = 7)] public string MeetingIconPath = "";
    [HsrField(Order = 8)] public string AvatarCardPrefabPath = "";
    [HsrField(Order = 3)] public string IconPath = "";
    [HsrField(Order = 4)] public string AvatarRoundIconPath = "";
    [HsrField(Order = 0)] public uint PassengerID;
    [HsrField(Order = 1)] public uint DiaryOrder;
    [HsrField(Order = 9)] public uint PassengerQuest;
    [HsrField(Order = 2)] public HsrTextId Name;
    [HsrField(Order = 10)] public HsrTextId UnlcokDesc;
    public override uint GetId() => unchecked((uint)(PassengerID));
}
