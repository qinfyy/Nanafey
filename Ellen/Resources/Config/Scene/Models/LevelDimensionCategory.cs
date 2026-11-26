// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum LevelDimensionCategory : int
 {
    Main = 0,
    StoryLine = 1,
    ActivityEarlyAccess = 2,
    ActivityFirstAccess = 3,
    Custom = 4,
    ActivityReview = 5,
    SocialPlayer = 6,
}
