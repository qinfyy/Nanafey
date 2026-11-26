// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelGroupMissionSavedValueCondition : LevelGroupAtmosphereLoadCondition
{
    [HsrField(Order = 0)] public uint MainMissionID;
    [HsrField(Order = 1)] public MissionCustomValue? MissionSavedValue;
    [HsrField(Order = 2)] public CompareType Operation = (CompareType)4;
    [HsrField(Order = 3)] public uint Value;
}
