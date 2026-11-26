// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class ChallengeMazeConfigRow : ExcelRowBase
{
    [HsrField(Order = 10)] public AttackDamageType[] DamageType2 = [];
    [HsrField(Order = 14)] public uint[] MonsterID2 = [];
    [HsrField(Order = 19)] public uint[] EventIDList1 = [];
    [HsrField(Order = 13)] public uint[] MonsterID1 = [];
    [HsrField(Order = 21)] public uint[] ConfigList2 = [];
    [HsrField(Order = 22)] public uint[] NpcMonsterIDList2 = [];
    [HsrField(Order = 23)] public uint[] EventIDList2 = [];
    [HsrField(Order = 9)] public AttackDamageType[] DamageType1 = [];
    [HsrField(Order = 18)] public uint[] NpcMonsterIDList1 = [];
    [HsrField(Order = 17)] public uint[] ConfigList1 = [];
    [HsrField(Order = 11)] public uint[] ChallengeTargetID = [];
    [HsrField(Order = 1)] public HsrTextId Name;
    [HsrField(Order = 12)] public uint StageNum;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 3)] public uint MapEntranceID;
    [HsrField(Order = 20)] public uint MazeGroupID2;
    [HsrField(Order = 2)] public uint GroupID;
    [HsrField(Order = 15)] public uint ChallengeCountDown;
    [HsrField(Order = 4)] public uint MapEntranceID2;
    [HsrField(Order = 6)] public uint PreChallengeMazeID;
    [HsrField(Order = 7)] public uint Floor;
    [HsrField(Order = 16)] public uint MazeGroupID1;
    [HsrField(Order = 24)] public uint MazeBuffID;
    [HsrField(Order = 8)] public uint RewardID;
    [HsrField(Order = 5)] public uint PreLevel;
    public override uint GetId() => unchecked((uint)(ID));
}
