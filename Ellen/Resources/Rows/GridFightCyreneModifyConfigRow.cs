// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class GridFightCyreneModifyConfigRow : ExcelRowBase
{
    [HsrField(Order = 5)] public HsrFixPoint[] ModifyValues = [];
    [HsrField(Order = 4)] public ModifyCalcOpType[] ModifyOps = [];
    [HsrField(Order = 3)] public uint[] ModifySkillIndexs = [];
    [HsrField(Order = 6)] public string CyreneMultipleValueKey = "";
    [HsrField(Order = 0)] public uint ModifyRoleID;
    [HsrField(Order = 2)] public GridFightSkillType ModifySkillType;
    [HsrField(Order = 1)] public uint ModifySkillID;
    public override uint GetId() => unchecked((uint)((int)ModifySkillID));
}
