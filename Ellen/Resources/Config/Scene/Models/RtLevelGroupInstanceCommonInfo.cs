// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class RtLevelGroupInstanceCommonInfo
{
    [HsrField(Order = 0)] public bool IsDelete;
    [HsrField(Order = 1)] public GroupCategory Category;
    [HsrField(Order = 2)] public GroupSaveType SaveType;
    [HsrField(Order = 3)] public bool IsHoyoGroup;
    [HsrField(Order = 4)] public LevelGroupLoadSide LoadSide;
    [HsrField(Order = 5)] public bool LoadOnInitial;
    [HsrField(Order = 6)] public uint GroupRefreshID;
    [HsrField(Order = 7)] public LevelGroupMissionConditionSet? UnloadCondition;
    [HsrField(Order = 8)] public LevelGroupMissionConditionSet? ForceUnloadCondition;
    [HsrField(Order = 9)] public LevelGroupSystemUnlockConditionSet? SystemUnlockCondition;
}
