// 依据 4.7.51 DummyDll 元数据及原生 FromBinary 重建。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Rows;

public sealed class AvatarGlobalBuffConfigRow : ExcelRowBase
{
    [HsrField(Order = 12)] public uint[] GameModeBlackList = [];
    [HsrField(Order = 9)] public uint[] SimpleExtraEffectIDList = [];
    [HsrField(Order = 7)] public HsrFixPoint[] SimpleParamList = [];
    [HsrField(Order = 14)] public uint[] TeamStageTypeBlackList = [];
    [HsrField(Order = 8)] public uint[] ExtraEffectIDList = [];
    [HsrField(Order = 6)] public HsrFixPoint[] ParamList = [];
    [HsrField(Order = 16)] public uint[] TrialBagStageTypeWhiteList = [];
    [HsrField(Order = 15)] public uint[] TeamBlackList = [];
    [HsrField(Order = 13)] public uint[] StageTypeBlackList = [];
    [HsrField(Order = 2)] public HsrTextId Name;
    [HsrField(Order = 3)] public HsrTextId SkillTag;
    [HsrField(Order = 5)] public HsrTextId SimpleDesc;
    [HsrField(Order = 4)] public HsrTextId Desc;
    [HsrField(Order = 10)] public bool AppendAvatarToBattle;
    [HsrField(Order = 0)] public uint AvatarID;
    [HsrField(Order = 1)] public uint SkillID;
    [HsrField(Order = 11)] public uint MazeBuffID;
    public override uint GetId() => unchecked((uint)(MazeBuffID));
}
