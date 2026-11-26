// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public class LevelPropStateIcon
{
    [HsrField(Order = 0)] public LevelPropStateIconCategory Category;
    [HsrField(Order = 1)] public PropState State;
    [HsrField(Order = 2)] public string TimeRewindState = "";
    [HsrField(Order = 3)] public uint IconID;
    [HsrField(Order = 4)] public string Color = "";
    [HsrField(Order = 5)] public string AnchorKey = "";
}
