// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarSkillTreeRow : ExcelRowBase
{
    [HsrField(Order = 19)] public uint[] SimpleExtraEffectIDList = [];
    [HsrField(Order = 14)] public string IconPath = "";
    [HsrField(Order = 17)] public string SimplePointDesc = "";
    [HsrField(Order = 15)] public string PointName = "";
    [HsrField(Order = 10)] public ItemConfig[] MaterialList = [];
    [HsrField(Order = 16)] public string PointDesc = "";
    [HsrField(Order = 13)] public uint[] LevelUpSkillID = [];
    [HsrField(Order = 23)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 9)] public AvatarPropertyValue[] StatusAddList = [];
    [HsrField(Order = 21)] public string AbilityName = "";
    [HsrField(Order = 8)] public uint[] PrePoint = [];
    [HsrField(Order = 18)] public uint[] ExtraEffectIDList = [];
    [HsrField(Order = 7)] public bool DefaultUnlock;
    [HsrField(Order = 6)] public uint MaxLevel;
    [HsrField(Order = 20)] public uint RecommendPriority;
    [HsrField(Order = 1)] public uint Level;
    [HsrField(Order = 4)] public uint PointType;
    [HsrField(Order = 0)] public uint PointID;
    [HsrField(Order = 11)] public uint AvatarLevelLimit;
    [HsrField(Order = 2)] public uint AvatarID;
    [HsrField(Order = 22)] public AvatarSkillTreePointTriggerKey PointTriggerKey;
    [HsrField(Order = 3)] public uint EnhancedID;
    [HsrField(Order = 12)] public uint AvatarPromotionLimit;
    [HsrField(Order = 5)] public AvatarSkillTreeAnchorType AnchorType;
    public override uint GetId() => unchecked((uint)(PointID * 100 + Level));
}
