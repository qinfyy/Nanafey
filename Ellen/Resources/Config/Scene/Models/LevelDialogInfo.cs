// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelDialogInfo
{
    [HsrField(Order = 0)] public string LevelGraph = "";
    [HsrField(Order = 1)] public LevelDialogPackInfo[] PackList = [];
    [HsrField(Order = 2)] public LevelGroupMissionConditionSet? EnableCondition;
    [HsrField(Order = 3)] public bool EnableDialogCamera = true;
}
