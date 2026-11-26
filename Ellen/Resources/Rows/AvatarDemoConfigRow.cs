// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarDemoConfigRow : ExcelRowBase
{
    [HsrField(Order = 8)] public string OperationRecordPath = "";
    [HsrField(Order = 16)] public uint[] ConfigList1 = [];
    [HsrField(Order = 4)] public uint[] SPList = [];
    [HsrField(Order = 13)] public string[] OverrideDisplaySkillTriggerKeyList = [];
    [HsrField(Order = 18)] public uint[] EventIDList1 = [];
    [HsrField(Order = 17)] public uint[] NpcMonsterIDList1 = [];
    [HsrField(Order = 3)] public uint[] TrialAvatarList = [];
    [HsrField(Order = 6)] public uint RaidID;
    [HsrField(Order = 14)] public uint MapEntranceID;
    [HsrField(Order = 5)] public uint RewardID;
    [HsrField(Order = 11)] public HsrTextId AvatarDemoGuide;
    [HsrField(Order = 15)] public uint MazeGroupID1;
    [HsrField(Order = 2)] public uint AvatarID;
    [HsrField(Order = 12)] public HsrTextId AvatarDemoTitle;
    [HsrField(Order = 21)] public bool EnableSwitchAvatar;
    [HsrField(Order = 20)] public bool NormalWaveNotShowDetail;
    [HsrField(Order = 19)] public bool EnableMazeSkillEffect;
    [HsrField(Order = 7)] public uint RandomSeed;
    [HsrField(Order = 0)] public uint StageID;
    [HsrField(Order = 1)] public AvatarDemoStageType StageType;
    [HsrField(Order = 10)] public uint GuideGroupID;
    [HsrField(Order = 9)] public uint ScoringGroupID;
    public override uint GetId() => unchecked((uint)(StageID));
}
