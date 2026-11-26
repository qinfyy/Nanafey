// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelMonsterInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public uint NPCMonsterID;
    [HsrField(Order = 8)] public string LevelGraph = "";
    [HsrField(Order = 9)] public AIConfigInfo? AIConfig;
    [HsrField(Order = 10)] public AIVariableValueSource? AIVariableSource;
    [HsrField(Order = 11)] public SOConfigInfo? SOConfig;
    [HsrField(Order = 12)] public bool LoadOnInitial = true;
    [HsrField(Order = 13)] public LevelGraphValueSource? ValueSource;
    [HsrField(Order = 14)] public uint CampID;
    [HsrField(Order = 15)] public BattleAreaReferenceInfo? BattleArea;
    [HsrField(Order = 16)] public LevelTriggerInfo? Trigger;
    [HsrField(Order = 17)] public LevelAnimatingObjectState InitialAnimState;
    [HsrField(Order = 18)] public bool IsSkipEventID;
    [HsrField(Order = 19)] public uint EventID;
    [HsrField(Order = 20)] public NPCMonsterPurposeType PurposeType;
    [HsrField(Order = 21)] public uint FarmElementID;
    [HsrField(Order = 22)] public int[] BoardShowList = [];
    [HsrField(Order = 23)] public bool IsNeedFade;
    [HsrField(Order = 24)] public ENpcLookAtMode DefaultLookAtMode = (ENpcLookAtMode)2;
    [HsrField(Order = 25)] public LevelNpcLookAtTargetInfo? DefaultLookAtTargetInfo;
    [HsrField(Order = 26)] public LevelLookAtPositionInfo? DefaultLookAtPositionInfo;
    [HsrField(Order = 27)] public uint NearestTeleportMappingInfoID;
    [HsrField(Order = 28)] public bool IsClientOnly;
    [HsrField(Order = 29)] public EntityTag[] TagList = [];
    [HsrField(Order = 30)] public LevelDialogInfo? Dialog;
    [HsrField(Order = 31)] public float DialogueTriggerRadius;
    [HsrField(Order = 32)] public HsrTextId OverrideNPCName;
    [HsrField(Order = 33)] public HsrTextId OverrideNPCTitle;
    [HsrField(Order = 34)] public JsonEnum? InteractIconType;
    [HsrField(Order = 35)] public LevelMonsterSpawnConfig? SpawnConfig;
}
