// 依据 4.7.51 客户端原生读取函数重建，不包含服务端派生状态。
using AnimeSDK.HSR.DesignData.Core;

namespace Ellen.Resources.Config.Scene.Models;

public enum DistrictSoundUsage : int
 {
    Default = 0,
    Room = 1,
    RoomPortal = 2,
    Transition = 3,
    NPCCrowd = 4,
    BGMEmotion = 5,
}
