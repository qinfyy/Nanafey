// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class MarbleSealRow : ExcelRowBase
{
    [HsrField(Order = 14)] public string Name = "";
    [HsrField(Order = 15)] public string Desc = "";
    [HsrField(Order = 11)] public string SmallIconPath = "";
    [HsrField(Order = 9)] public string IconPath = "";
    [HsrField(Order = 25)] public string VoiceType = "";
    [HsrField(Order = 13)] public uint[] BuffIDList = [];
    [HsrField(Order = 8)] public string PrefabPath = "";
    [HsrField(Order = 24)] public uint[] CommonTalkIDList = [];
    [HsrField(Order = 12)] public string SmallEnemyIconPath = "";
    [HsrField(Order = 10)] public string EnemyIconPath = "";
    [HsrField(Order = 4)] public float Mass;
    [HsrField(Order = 6)] public int Hp;
    [HsrField(Order = 3)] public float Size;
    [HsrField(Order = 26)] public uint VideoID;
    [HsrField(Order = 28)] public bool IsShow;
    [HsrField(Order = 17)] public uint UnlockBuySubMissionID;
    [HsrField(Order = 19)] public uint UnlockSubMissionID;
    [HsrField(Order = 7)] public float MaxSpeed;
    [HsrField(Order = 20)] public uint AiStrategyID;
    [HsrField(Order = 21)] public uint LevelUpPriority;
    [HsrField(Order = 27)] public HsrTextId UnlockHint;
    [HsrField(Order = 23)] public uint ShopTalkID;
    [HsrField(Order = 16)] public uint Price;
    [HsrField(Order = 22)] public uint ActionPriority;
    [HsrField(Order = 0)] public uint ID;
    [HsrField(Order = 1)] public uint ActivityID;
    [HsrField(Order = 5)] public int Attack;
    [HsrField(Order = 18)] public uint UnlockShowSubMissionID;
    [HsrField(Order = 2)] public MultiPlayerGameMode GameMode;
    public override uint GetId() => unchecked((uint)(ID));
}
