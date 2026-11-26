// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class BackGroundMusicConfigRow : ExcelRowBase
{
    [HsrField(Order = 3)] public HsrTextId UnlockDesc;
    [HsrField(Order = 4)] public HsrTextId BGMDesc;
    [HsrField(Order = 5)] public bool Unlock;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 2)] public HsrTextId MusicName;
    [HsrField(Order = 1)] public uint GroupID;
    public override uint GetId() => unchecked((uint)(ID));
}
