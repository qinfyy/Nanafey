// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelLittleGameInfo : NamedLevelObjectInfo
{
    [HsrField(Order = 7)] public float RotX;
    [HsrField(Order = 8)] public float RotZ;
    [HsrField(Order = 9)] public LittleGameType GameType;
    [HsrField(Order = 10)] public string LevelConfigPath = "";
    [HsrField(Order = 11)] public LevelLittleGameLoadType LoadType;
    [HsrField(Order = 12)] public bool EnableDelayLoad = true;
    [HsrField(Order = 13)] public string LoadGroupPropertyName = "";
    [HsrField(Order = 14)] public short[] LoadGroupPropertyValues = [];
    [HsrField(Order = 15)] public LittleGameLevelVarBindingMap? LevelVarBinding;
    [HsrField(Order = 16)] public bool EnableOverrideLodTemplate;
    [HsrField(Order = 17)] public EntityLodTemplateName LodTemplateOverride;
    [HsrField(Order = 18)] public string PuzzleAreaName = "";
    [HsrField(Order = 19)] public bool AdditiveLoadArea;
    [HsrField(Order = 20)] public bool HideAllEntityOnEnter;
    [HsrField(Order = 21)] public bool HideCurrentGroupEntityOnEnter = true;
    [HsrField(Order = 22)] public uint[] GroupsToKeepOnEnter = [];
    [HsrField(Order = 23)] public LittleGameNavInfo? NavInfo;
    [HsrField(Order = 24)] public bool IsEnablePVS;
    [HsrField(Order = 25)] public LittleGameRequireMissionInfo? RequireMissionInfo;
    [HsrField(Order = 26)] public uint[] MinimapFogIDList = [];
    [HsrField(Order = 27)] public LittleGameSandboxProfileRef? SandboxProfileRef;
}
