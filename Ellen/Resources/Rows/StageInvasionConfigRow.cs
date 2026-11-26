// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class StageInvasionConfigRow : ExcelRowBase
{
    [HsrField(Order = 2)] public IDBNLIKLDKJ[] MonsterInvasionList = [];
    [HsrField(Order = 0)] public uint StageID;
    [HsrField(Order = 1)] public uint InvasionID;
    public override uint GetId() => unchecked((uint)(StageID));
}
