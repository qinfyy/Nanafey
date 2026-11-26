// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MazeSkillRow : ExcelRowBase
{
    [HsrField(Order = 6)] public string SkillTriggerKey = "";
    [HsrField(Order = 3)] public HsrTextId MazeSkillDesc;
    [HsrField(Order = 7)] public uint Priority;
    [HsrField(Order = 0)] public uint MazeSkillId;
    [HsrField(Order = 5)] public uint MPCost;
    [HsrField(Order = 4)] public uint RelatedAvatarSkill;
    [HsrField(Order = 2)] public uint MazeSkilltype;
    [HsrField(Order = 1)] public HsrTextId MazeSkillName;
    public override uint GetId() => unchecked((uint)(MazeSkillId));
}
