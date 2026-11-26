// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum FloorInstanceType : int
 {
    Anchor = 0,
    Monster = 1,
    Prop = 2,
    Waypoint = 3,
    Pathway = 4,
    BattleArea = 5,
    NPC = 6,
    Crowd = 7,
    Pedestrian = 8,
    PedestrianV2 = 9,
    Audience = 10,
    District = 11,
    SmartObject = 12,
    Curve = 13,
    LittleGame = 14,
    CountOrGroup = 15,
}
